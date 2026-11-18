
using UnityEngine;
using UnityEngine.InputSystem;

public class DriverEjectionController : MonoBehaviour
{
    [Header("Vehicle")]
    [SerializeField] private Rigidbody carRigidbody;

    [Header("Driver Rigidbody")]
    [SerializeField] private Rigidbody hipsRigidbody;

    [Header("Vehicle Attachment Joints")]
    [SerializeField] private ConfigurableJoint seatJoint;
    [SerializeField] private ConfigurableJoint leftHandJoint;
    [SerializeField] private ConfigurableJoint rightHandJoint;

    [Header("Manual Ejection")]
    [SerializeField] private bool allowManualEjection = true;

    [Header("Ejection Settings")]
    [SerializeField] private float forwardImpulse = 4f;
    [SerializeField] private float upwardImpulse = 5f;
    [SerializeField] private float inheritedVelocityMultiplier = 0f;

    private Rigidbody[] ragdollBodies;
    private bool isEjected;

    public bool IsEjected => isEjected;

    private void Awake()
    {
        ragdollBodies = GetComponentsInChildren<Rigidbody>();
    }

    public void SetManualEjectionEnabled(bool enabled)
    {
        allowManualEjection = enabled;
    }

    private void Update()
    {
        if (isEjected || !allowManualEjection)
            return;

        bool keyboardEject =
            Keyboard.current != null &&
            Keyboard.current.kKey.wasPressedThisFrame;

        bool gamepadEject =
            Gamepad.current != null &&
            Gamepad.current.buttonNorth.wasPressedThisFrame;

        if (keyboardEject || gamepadEject)
            EjectDriver();
    }

    // Preserves the original manual launch behavior.
    public void EjectDriver()
    {
        if (isEjected)
            return;

        if (carRigidbody == null)
        {
            Debug.LogError(
                "[BumperBattle] Missing car Rigidbody.",
                this
            );
            return;
        }

        EjectDriverInDirection(
            carRigidbody.transform.forward
        );
    }

    // Used by the network knockout system.
    public void EjectDriverInDirection(Vector3 direction)
    {
        if (isEjected)
            return;

        if (carRigidbody == null || hipsRigidbody == null)
        {
            Debug.LogError(
                "[BumperBattle] Missing car or hips Rigidbody.",
                this
            );
            return;
        }

        if (seatJoint == null)
        {
            Debug.LogError(
                "[BumperBattle] Missing seat joint.",
                this
            );
            return;
        }

        isEjected = true;

        Vector3 carVelocity =
            carRigidbody.GetPointVelocity(
                hipsRigidbody.worldCenterOfMass
            );

        // Release only the vehicle attachments.
        ReleaseJoint(leftHandJoint);
        ReleaseJoint(rightHandJoint);
        ReleaseJoint(seatJoint);

        Vector3 horizontalDirection =
            Vector3.ProjectOnPlane(direction, Vector3.up);

        if (horizontalDirection.sqrMagnitude < 0.001f)
        {
            horizontalDirection =
                Vector3.ProjectOnPlane(
                    carRigidbody.transform.forward,
                    Vector3.up
                );
        }

        if (horizontalDirection.sqrMagnitude < 0.001f)
            horizontalDirection = Vector3.forward;

        horizontalDirection.Normalize();

        Vector3 launchVelocity =
            horizontalDirection * forwardImpulse +
            Vector3.up * upwardImpulse;

        Vector3 inheritedVelocity =
            carVelocity * inheritedVelocityMultiplier;

        foreach (Rigidbody body in ragdollBodies)
        {
            if (body == null || body.isKinematic)
                continue;

            body.AddForce(
                launchVelocity + inheritedVelocity,
                ForceMode.VelocityChange
            );
        }

        Debug.Log(
            $"[BumperBattle] Driver ejected | " +
            $"Direction: {horizontalDirection}",
            this
        );
    }

    private void ReleaseJoint(ConfigurableJoint joint)
    {
        if (joint != null)
        {
            Destroy(joint);
        }
    }
}
