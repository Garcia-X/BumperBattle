
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;

public class BumperNetworkPlayer : NetworkBehaviour
{
    [Header("Vehicle References")]
    [SerializeField] private BumperCarController carController;
    [SerializeField] private BumperCarCameraSpawner cameraSpawner;

    [Header("Spawn Positions")]
    [SerializeField] private Vector3 hostSpawnPosition =
        new Vector3(-4f, 1f, 0f);

    [SerializeField] private Vector3 clientSpawnPosition =
        new Vector3(4f, 1f, 0f);

    [Header("Input Debugging")]
    [SerializeField] private bool showInputLogs = false;

    private float throttleInput;
    private float steeringInput;
    private float nextLogTime;

    private const float InputLogInterval = 0.5f;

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
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        // The server controls vehicle physics.
        if (carController != null)
        {
            carController.enabled = IsServer;
            carController.ClearInput();
        }

        // Only the server chooses spawn positions.
        if (IsServer)
        {
            Vector3 spawnPosition =
                OwnerClientId == NetworkManager.ServerClientId
                    ? hostSpawnPosition
                    : clientSpawnPosition;

            transform.position = spawnPosition;
        }

        // Only the local owner creates a camera.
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

        Debug.Log(
            $"[BumperBattle Network] Player spawned | " +
            $"Owner ID: {OwnerClientId} | " +
            $"IsOwner: {IsOwner} | " +
            $"IsServer: {IsServer}",
            this
        );
    }

    private void Update()
    {
        if (!IsSpawned || !IsOwner)
            return;

        ReadLocalInput();

        // The host can apply its own input directly.
        if (IsServer)
        {
            ApplyServerInput(throttleInput, steeringInput);
        }
        else
        {
            // Remote owners send input to the host.
            SubmitInputRpc(throttleInput, steeringInput);
        }

        if (showInputLogs && Time.unscaledTime >= nextLogTime)
        {
            nextLogTime =
                Time.unscaledTime + InputLogInterval;

            Debug.Log(
                $"[BumperBattle Input] " +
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
        // Reject input from clients that do not own
        // this network player object.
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
