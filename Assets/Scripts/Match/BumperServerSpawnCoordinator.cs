
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;

public class BumperServerSpawnCoordinator : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private BumperDynamicSpawnManager spawnManager;

    [SerializeField]
    private NetworkObject networkPlayerPrefab;

    [Header("Player Limits")]
    [SerializeField, Range(2, 8)]
    private int maximumPlayers = 8;

    [Header("Spawn Retry")]
    [SerializeField, Min(0.1f)]
    private float retryDelay = 1f;

    [Header("Debugging")]
    [SerializeField]
    private bool showSpawnLogs = true;

    private NetworkManager networkManager;

    private readonly Dictionary<ulong, NetworkObject>
        spawnedPlayers = new Dictionary<ulong, NetworkObject>();

    private readonly HashSet<ulong>
        pendingPlayers = new HashSet<ulong>();

    private readonly Dictionary<ulong, Vector3>
        reservedPositions = new Dictionary<ulong, Vector3>();

    private IEnumerator Start()
    {
        if (spawnManager == null)
        {
            spawnManager =
                FindAnyObjectByType<BumperDynamicSpawnManager>();
        }

        if (spawnManager == null ||
            networkPlayerPrefab == null)
        {
            Debug.LogError(
                "[BumperBattle Spawn] " +
                "Spawn Manager or Network Player Prefab missing.",
                this
            );

            yield break;
        }

        while (NetworkManager.Singleton == null)
            yield return null;

        networkManager = NetworkManager.Singleton;

        networkManager.OnClientConnectedCallback +=
            HandleClientConnected;

        networkManager.OnClientDisconnectCallback +=
            HandleClientDisconnected;

        while (networkManager != null &&
               !networkManager.IsListening)
        {
            yield return null;
        }

        if (networkManager == null)
            yield break;

        if (networkManager.IsServer)
        {
            foreach (ulong clientId in
                networkManager.ConnectedClientsIds)
            {
                HandleClientConnected(clientId);
            }
        }
    }

    private void HandleClientConnected(ulong clientId)
    {
        if (networkManager == null ||
            !networkManager.IsServer)
            return;

        if (spawnedPlayers.ContainsKey(clientId) ||
            pendingPlayers.Contains(clientId))
            return;

        if (spawnedPlayers.Count +
            pendingPlayers.Count >= maximumPlayers)
        {
            Debug.LogWarning(
                $"[BumperBattle Spawn] Player limit reached: " +
                $"{clientId}",
                this
            );

            if (clientId != NetworkManager.ServerClientId)
                networkManager.DisconnectClient(clientId);

            return;
        }

        pendingPlayers.Add(clientId);
        StartCoroutine(SpawnPlayerWhenSafe(clientId));
    }

    private IEnumerator SpawnPlayerWhenSafe(ulong clientId)
    {
        while (networkManager != null &&
               networkManager.IsServer &&
               networkManager.ConnectedClients.ContainsKey(clientId))
        {
            if (spawnManager.TryFindSafeSpawn(
                out Vector3 position,
                out Quaternion rotation))
            {
                // Reserve before another player is processed.
                spawnManager.ReserveSpawn(position);
                reservedPositions[clientId] = position;

                NetworkObject instance = Instantiate(
                    networkPlayerPrefab,
                    position,
                    rotation
                );

                if (instance == null)
                {
                    ReleaseReservation(clientId);
                    break;
                }

                // Create the player's official NGO PlayerObject.
                instance.SpawnAsPlayerObject(clientId, true);

                spawnedPlayers[clientId] = instance;
                pendingPlayers.Remove(clientId);

                if (showSpawnLogs)
                {
                    Debug.Log(
                        "[BumperBattle Spawn] " +
                        $"Spawned Player {clientId} at {position}",
                        this
                    );
                }

                // The car now occupies this location.
                // The reservation is no longer necessary.
                ReleaseReservation(clientId);
                yield break;
            }

            if (showSpawnLogs)
            {
                Debug.LogWarning(
                    $"[BumperBattle Spawn] Waiting for safe " +
                    $"location for Player {clientId}.",
                    this
                );
            }

            yield return new WaitForSeconds(retryDelay);
        }

        pendingPlayers.Remove(clientId);
    }

    private void ReleaseReservation(ulong clientId)
    {
        if (reservedPositions.TryGetValue(
            clientId, out Vector3 position))
        {
            if (spawnManager != null)
                spawnManager.ReleaseSpawn(position);

            reservedPositions.Remove(clientId);
        }
    }

    private void HandleClientDisconnected(ulong clientId)
    {
        pendingPlayers.Remove(clientId);
        ReleaseReservation(clientId);
        spawnedPlayers.Remove(clientId);
    }

    private void OnDestroy()
    {
        if (networkManager == null)
            return;

        networkManager.OnClientConnectedCallback -=
            HandleClientConnected;

        networkManager.OnClientDisconnectCallback -=
            HandleClientDisconnected;
    }
}
