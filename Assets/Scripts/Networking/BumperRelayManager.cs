
using System;
using System.Threading.Tasks;
using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;

public class BumperRelayManager : MonoBehaviour
{
    [Header("Relay Settings")]
    [SerializeField, Min(1)]
    private int maxJoiningPlayers = 3;

    [Header("Connection Status")]
    [SerializeField] private string joinCode = "";
    [SerializeField] private string status = "Not connected";

    private bool busy;

    public string JoinCode => joinCode;
    public string Status => status;
    public bool IsBusy => busy;

    private async Task InitializeServices()
    {
        if (UnityServices.State != ServicesInitializationState.Initialized)
        {
            await UnityServices.InitializeAsync();
        }

        if (!AuthenticationService.Instance.IsSignedIn)
        {
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }
    }

    public async Task<bool> CreateMatch()
    {
        if (busy)
            return false;

        NetworkManager manager = NetworkManager.Singleton;

        if (manager == null || manager.IsListening)
        {
            status = "NetworkManager unavailable or already running.";
            return false;
        }

        UnityTransport transport =
            manager.GetComponent<UnityTransport>();

        if (transport == null)
        {
            status = "Unity Transport component missing.";
            return false;
        }

        busy = true;
        joinCode = "";
        status = "Creating Relay match...";

        try
        {
            await InitializeServices();

            Allocation allocation =
                await RelayService.Instance.CreateAllocationAsync(
                    maxJoiningPlayers
                );

            transport.SetRelayServerData(
                AllocationUtils.ToRelayServerData(
                    allocation,
                    "dtls"
                )
            );

            string newCode =
                await RelayService.Instance.GetJoinCodeAsync(
                    allocation.AllocationId
                );

            if (!manager.StartHost())
            {
                status = "Host failed to start.";
                return false;
            }

            joinCode = newCode;
            status = "Hosting match";

            Debug.Log(
                $"[BumperBattle Relay] Host started. " +
                $"Join Code: {joinCode}",
                this
            );

            return true;
        }
        catch (Exception exception)
        {
            status = "Create Match failed: " + exception.Message;

            Debug.LogError(
                $"[BumperBattle Relay] {exception}",
                this
            );

            return false;
        }
        finally
        {
            busy = false;
        }
    }

    public async Task<bool> JoinMatch(string code)
    {
        if (busy)
            return false;

        NetworkManager manager = NetworkManager.Singleton;

        if (manager == null || manager.IsListening)
        {
            status = "NetworkManager unavailable or already running.";
            return false;
        }

        UnityTransport transport =
            manager.GetComponent<UnityTransport>();

        if (transport == null)
        {
            status = "Unity Transport component missing.";
            return false;
        }

        string normalizedCode =
            (code ?? "").Trim().ToUpperInvariant();

        if (string.IsNullOrEmpty(normalizedCode))
        {
            status = "Enter a join code.";
            return false;
        }

        busy = true;
        status = "Joining Relay match...";

        try
        {
            await InitializeServices();

            JoinAllocation allocation =
                await RelayService.Instance.JoinAllocationAsync(
                    normalizedCode
                );

            transport.SetRelayServerData(
                AllocationUtils.ToRelayServerData(
                    allocation,
                    "dtls"
                )
            );

            if (!manager.StartClient())
            {
                status = "Client failed to start.";
                return false;
            }

            joinCode = normalizedCode;
            status = "Connecting to host...";

            Debug.Log(
                "[BumperBattle Relay] Client startup requested.",
                this
            );

            return true;
        }
        catch (Exception exception)
        {
            status = "Join Match failed: " + exception.Message;

            Debug.LogError(
                $"[BumperBattle Relay] {exception}",
                this
            );

            return false;
        }
        finally
        {
            busy = false;
        }
    }

    public void LeaveMatch()
    {
        if (busy)
            return;

        NetworkManager manager = NetworkManager.Singleton;

        if (manager != null && manager.IsListening)
        {
            manager.Shutdown();
        }

        joinCode = "";
        status = "Disconnected";
    }
}
