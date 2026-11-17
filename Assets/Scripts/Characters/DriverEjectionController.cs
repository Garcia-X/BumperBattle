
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
    private bool isEjected = false;

    public bool IsEjected => isEjected;

    private void Awake()
    {
        // Collect the physics bodies belonging to this driver.
        ragdollBodies = GetComponentsInChildren<Rigidbody>();
    }

    private void Update()
    {
        if (isEjected || !allowManualEjection)
            return;

        // Keyboard: K
        bool keyboardEject =
            Keyboard.current != null &&
            Keyboard.current.kKey.wasPressedThisFrame;

        // Controller: Y / Triangle
        bool gamepadEject =
            Gamepad.current != null &&
            Gamepad.current.buttonNorth.wasPressedThisFrame;

        if (keyboardEject || gamepadEject)
        {
            EjectDriver();
        }
    }

    // Existing manual ejection method.
    public void EjectDriver()
    {
        if (carRigidbody == null)
        {
            Debug.LogError(
                "Ejection failed: Car Rigidbody is missing.",
                this
            );
            return;
        }

        Vector3 forwardDirection =
            Vector3.ProjectOnPlane(
                carRigidbody.transform.forward,
                Vector3.up
            );

        if (forwardDirection.sqrMagnitude < 0.001f)
            forwardDirection = Vector3.forward;

        EjectDriverInDirection(forwardDirection);
    }

    // Called by the collision knockout detector.
    public void EjectDriverInDirection(Vector3 direction)
    {
        if (isEjected)
            return;

        if (carRigidbody == null || hipsRigidbody == null)
        {
            Debug.LogError(
                "Ejection failed: Missing car or hips Rigidbody.",
                this
            );
            return;
        }

        if (seatJoint == null)
        {
            Debug.LogError(
                "Ejection failed: Seat Joint is missing.",
                this
            );
            return;
        }

        // Prevent repeated ejections.
        isEjected = true;

        // Capture the car's velocity before release.
        Vector3 carVelocity =
            carRigidbody.GetPointVelocity(
                hipsRigidbody.worldCenterOfMass
            );

        // Release vehicle attachments only.
        // Internal ragdoll joints remain intact.
        ReleaseJoint(leftHandJoint);
        ReleaseJoint(rightHandJoint);
        ReleaseJoint(seatJoint);

        // Normalize the horizontal launch direction.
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

        // Combine directional movement with upward lift.
        Vector3 launchVelocity =
            horizontalDirection * forwardImpulse +
            Vector3.up * upwardImpulse;

        Vector3 inheritedVelocity =
            carVelocity * inheritedVelocityMultiplier;

        // Launch the entire ragdoll together.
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
            $"[BumperBattle] Driver ejected! " +
            $"Direction: {horizontalDirection} | " +
            $"Launch Velocity: {launchVelocity}",
            this
        );
    }

    private void ReleaseJoint(ConfigurableJoint joint)
    {
        if (joint != null)
        {
            // Unity destroys the component at the end
            // of the current frame.
            Destroy(joint);
        }
    }
}
