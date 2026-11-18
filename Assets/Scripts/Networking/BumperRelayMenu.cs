
using UnityEngine;
using Unity.Netcode;

public class BumperRelayMenu : MonoBehaviour
{
    [SerializeField] private BumperRelayManager relayManager;

    private string enteredCode = "";

    private void Awake()
    {
        if (relayManager == null)
        {
            relayManager =
                GetComponent<BumperRelayManager>();
        }
    }

    private void OnGUI()
    {
        if (relayManager == null)
            return;

        GUILayout.BeginArea(
            new Rect(20, 20, 310, 260),
            GUI.skin.box
        );

        GUILayout.Label("BUMPERBATTLE ONLINE");

        GUILayout.Space(10);

        GUILayout.Label("Status: " + relayManager.Status);

        NetworkManager manager = NetworkManager.Singleton;

        bool connected =
            manager != null && manager.IsListening;

        GUI.enabled = !relayManager.IsBusy && !connected;

        if (GUILayout.Button("CREATE MATCH", GUILayout.Height(35)))
        {
            _ = relayManager.CreateMatch();
        }

        GUILayout.Space(8);

        GUILayout.Label("Join Code:");

        enteredCode = GUILayout.TextField(
            enteredCode,
            16
        );

        if (GUILayout.Button("JOIN MATCH", GUILayout.Height(35)))
        {
            _ = relayManager.JoinMatch(enteredCode);
        }

        GUI.enabled = true;

        if (!string.IsNullOrEmpty(relayManager.JoinCode))
        {
            GUILayout.Space(10);
            GUILayout.Label(
                "Code: " + relayManager.JoinCode
            );
        }

        if (connected)
        {
            if (GUILayout.Button("LEAVE MATCH"))
            {
                relayManager.LeaveMatch();
            }
        }

        GUILayout.EndArea();
    }
}
