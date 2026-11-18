
using System.Collections;
using UnityEngine;
using Unity.Netcode;

#if UNITY_EDITOR
using Unity.Multiplayer.PlayMode;
#endif

public class BumperNetworkBootstrap : MonoBehaviour
{
    [Header("Connection Mode")]
    [SerializeField] private bool useLocalAutoStart = true;

    [Header("Local Testing")]
    [SerializeField] private float clientStartDelay = 1.5f;

    private IEnumerator Start()
    {
        // Relay mode starts through the online menu.
        if (!useLocalAutoStart)
            yield break;

        NetworkManager manager = NetworkManager.Singleton;

        if (manager == null)
        {
            Debug.LogError(
                "[BumperBattle] NetworkManager missing.",
                this
            );
            yield break;
        }

        if (manager.IsListening)
            yield break;

#if UNITY_EDITOR
        if (CurrentPlayer.IsMainEditor)
        {
            bool started = manager.StartHost();

            Debug.Log(
                started
                    ? "[BumperBattle] Local HOST started."
                    : "[BumperBattle] Local HOST failed.",
                this
            );
        }
        else
        {
            yield return new WaitForSecondsRealtime(
                Mathf.Max(0f, clientStartDelay)
            );

            if (manager == null || manager.IsListening)
                yield break;

            bool started = manager.StartClient();

            Debug.Log(
                started
                    ? "[BumperBattle] Local CLIENT started."
                    : "[BumperBattle] Local CLIENT failed.",
                this
            );
        }
#else
        // Standalone builds use the online menu.
        // No automatic host or client startup.
        yield break;
#endif
    }
}
