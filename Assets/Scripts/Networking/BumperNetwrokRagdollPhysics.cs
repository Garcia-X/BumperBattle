
using UnityEngine;
using Unity.Netcode;

public class BumperNetworkRagdollPhysics : NetworkBehaviour
{
    [Header("Ragdoll Root")]
    [SerializeField] private Transform ragdollRoot;

    private Rigidbody[] ragdollBodies;

    private void Awake()
    {
        if (ragdollRoot == null)
        {
            Debug.LogError(
                "[BumperBattle] Ragdoll root is missing.",
                this
            );
            return;
        }

        ragdollBodies =
            ragdollRoot.GetComponentsInChildren<Rigidbody>(true);
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (ragdollBodies == null)
            return;

        // The host simulates the real ragdoll.
        // Clients will receive synchronized poses later.
        bool simulatePhysics = IsServer;

        foreach (Rigidbody body in ragdollBodies)
        {
            if (body == null)
                continue;

            body.isKinematic = !simulatePhysics;

            if (!simulatePhysics)
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }
        }

        Debug.Log(
            $"[BumperBattle Ragdoll] " +
            $"Owner: {OwnerClientId} | " +
            $"Server Physics: {simulatePhysics}",
            this
        );
    }
}
