
using System.Collections;
using UnityEngine;
using Unity.Netcode;

#if UNITY_EDITOR
using Unity.Multiplayer.PlayMode;
#endif

public class BumperNetworkBootstrap : MonoBehaviour
{
    [Header("Local Network Testing")]
    [SerializeField] private bool autoStart = true;
    [SerializeField] private float clientStartDelay = 1.5f;

    private IEnumerator Start()
    {
        if (!autoStart)
            yield break;

        NetworkManager manager = NetworkManager.Singleton;

        if (manager == null)
        {
            Debug.LogError(
                "[BumperBattle] NetworkManager not found.",
                this
            );
            yield break;
        }

        // Never start a second network session.
        if (manager.IsListening)
            yield break;

#if UNITY_EDITOR
        // The main Editor is the host.
        // Multiplayer Play Mode virtual players are clients.
        if (CurrentPlayer.IsMainEditor)
        {
            Debug.Log(
                "[BumperBattle] Starting HOST...",
                this
            );

            bool started = manager.StartHost();

            Debug.Log(
                started
                    ? "[BumperBattle] HOST started."
                    : "[BumperBattle] HOST failed to start.",
                this
            );
        }
        else
        {
            // Give the host time to begin listening.
            yield return new WaitForSecondsRealtime(
                Mathf.Max(0f, clientStartDelay)
            );

            if (manager == null || manager.IsListening)
                yield break;

            Debug.Log(
                "[BumperBattle] Starting CLIENT...",
                this
            );

            bool started = manager.StartClient();

            Debug.Log(
                started
                    ? "[BumperBattle] CLIENT startup requested."
                    : "[BumperBattle] CLIENT failed to start.",
                this
            );
        }
#else
        // Temporary behavior for standalone local tests.
        bool started = manager.StartHost();

        Debug.Log(
            started
                ? "[BumperBattle] Standalone HOST started."
                : "[BumperBattle] Standalone HOST failed.",
            this
        );
#endif
    }
}
