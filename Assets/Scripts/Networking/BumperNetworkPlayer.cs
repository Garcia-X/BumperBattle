
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;

public class BumperNetworkPlayer : NetworkBehaviour
{
    [Header("Vehicle References")]
    [SerializeField]
    private BumperCarController carController;

    [SerializeField]
    private BumperCarCameraSpawner cameraSpawner;

    [Header("Driver References")]
    [SerializeField]
    private DriverEjectionController driverEjection;

    [Header("Input Debugging")]
    [SerializeField]
    private bool showInputLogs = false;

    private float throttleInput;
    private float steeringInput;
    private float nextLogTime;

    private const float InputLogInterval = 0.5f;

    private readonly NetworkVariable<bool> isKnockedOut =
        new NetworkVariable<bool>(
            false,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

    private readonly NetworkVariable<Vector3> knockoutDirection =
        new NetworkVariable<Vector3>(
            Vector3.forward,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

    private void Awake()
    {
        if (carController == null)
        {
            carController =
                GetComponentInChildren<BumperCarController>(true);
        }

        if (cameraSpawner == null)
        {
            cameraSpawner =
                GetComponentInChildren<BumperCarCameraSpawner>(true);
        }

        if (driverEjection == null)
        {
            driverEjection =
                GetComponentInChildren<DriverEjectionController>(true);
        }
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (driverEjection != null)
        {
            driverEjection.SetManualEjectionEnabled(false);
        }

        // Only the host simulates vehicle physics.
        if (carController != null)
        {
            carController.enabled = IsServer;
            carController.ClearInput();
        }

        // The spawn coordinator now chooses positions.
        // No hardcoded player placement here.

        if (IsOwner)
        {
            if (cameraSpawner != null)
            {
                cameraSpawner.SpawnCamera();
            }
            else
            {
                Debug.LogWarning(
                    "[BumperBattle] Camera spawner missing.",
                    this
                );
            }
        }

        if (isKnockedOut.Value)
        {
            ApplyLocalKnockout(
                knockoutDirection.Value
            );
        }

        Debug.Log(
            "[BumperBattle Network] " +
            $"Player spawned | Owner: {OwnerClientId} | " +
            $"IsOwner: {IsOwner} | IsServer: {IsServer}",
            this
        );
    }

    private void Update()
    {
        if (!IsSpawned || !IsOwner)
            return;

        ReadLocalInput();

        if (IsServer)
        {
            ApplyServerInput(
                throttleInput,
                steeringInput
            );
        }
        else
        {
            SubmitInputRpc(
                throttleInput,
                steeringInput
            );
        }

        if (showInputLogs &&
            Time.unscaledTime >= nextLogTime)
        {
            nextLogTime =
                Time.unscaledTime + InputLogInterval;

            Debug.Log(
                "[BumperBattle Input] " +
                $"Owner {OwnerClientId} | " +
                $"Throttle: {throttleInput:F2} | " +
                $"Steering: {steeringInput:F2}",
                this
            );
        }
    }

    private void ReadLocalInput()
    {
        float keyboardThrottle = 0f;
        float keyboardSteering = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed)
                keyboardThrottle += 1f;

            if (Keyboard.current.sKey.isPressed)
                keyboardThrottle -= 1f;

            if (Keyboard.current.aKey.isPressed)
                keyboardSteering -= 1f;

            if (Keyboard.current.dKey.isPressed)
                keyboardSteering += 1f;
        }

        float gamepadThrottle = 0f;
        float gamepadSteering = 0f;

        if (Gamepad.current != null)
        {
            gamepadThrottle =
                Gamepad.current.rightTrigger.ReadValue() -
                Gamepad.current.leftTrigger.ReadValue();

            gamepadSteering =
                Gamepad.current.leftStick.ReadValue().x;
        }

        throttleInput =
            Mathf.Abs(gamepadThrottle) >
            Mathf.Abs(keyboardThrottle)
                ? gamepadThrottle
                : keyboardThrottle;

        steeringInput =
            Mathf.Abs(gamepadSteering) >
            Mathf.Abs(keyboardSteering)
                ? gamepadSteering
                : keyboardSteering;
    }

    [Rpc(SendTo.Server)]
    private void SubmitInputRpc(
        float throttle,
        float steering,
        RpcParams rpcParams = default)
    {
        if (rpcParams.Receive.SenderClientId != OwnerClientId)
            return;

        ApplyServerInput(throttle, steering);
    }

    private void ApplyServerInput(
        float throttle,
        float steering)
    {
        if (!IsServer || carController == null)
            return;

        carController.SetInput(throttle, steering);
    }

    public void TriggerNetworkKnockout(Vector3 direction)
    {
        if (!IsSpawned || !IsServer ||
            isKnockedOut.Value)
        {
            return;
        }

        if (driverEjection == null)
        {
            Debug.LogError(
                "[BumperBattle] Missing ejection controller.",
                this
            );

            return;
        }

        Vector3 flatDirection =
            Vector3.ProjectOnPlane(
                direction,
                Vector3.up
            );

        if (flatDirection.sqrMagnitude < 0.001f)
        {
            flatDirection = transform.forward;
            flatDirection.y = 0f;
        }

        if (flatDirection.sqrMagnitude < 0.001f)
            flatDirection = Vector3.forward;

        flatDirection.Normalize();

        knockoutDirection.Value = flatDirection;
        isKnockedOut.Value = true;

        ApplyLocalKnockout(flatDirection);
        ReceiveKnockoutRpc(flatDirection);

        Debug.Log(
            "[BumperBattle Network] " +
            $"Knockout synchronized | Victim: {OwnerClientId}",
            this
        );
    }

    [Rpc(SendTo.NotServer)]
    private void ReceiveKnockoutRpc(Vector3 direction)
    {
        ApplyLocalKnockout(direction);
    }

    private void ApplyLocalKnockout(Vector3 direction)
    {
        if (driverEjection == null ||
            driverEjection.IsEjected)
        {
            return;
        }

        // Step 10.6A visual ragdoll behavior.
        // Preserve the working local client ejection.
        if (!IsServer)
        {
            Rigidbody[] bodies =
                driverEjection.GetComponentsInChildren<Rigidbody>();

            foreach (Rigidbody body in bodies)
            {
                if (body != null)
                    body.isKinematic = false;
            }
        }

        driverEjection.EjectDriverInDirection(direction);
    }

    public override void OnNetworkDespawn()
    {
        if (carController != null)
        {
            carController.ClearInput();
            carController.enabled = false;
        }

        base.OnNetworkDespawn();
    }
}
