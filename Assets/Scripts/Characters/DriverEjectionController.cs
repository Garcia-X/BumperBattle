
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

    [Header("Ejection Settings")]
    [SerializeField] private float forwardImpulse = 4f;
    [SerializeField] private float upwardImpulse = 5f;
    [SerializeField] private float inheritedVelocityMultiplier = 0f;

    private Rigidbody[] ragdollBodies;
    private bool isEjected = false;

    private void Awake()
    {
        // Find every Rigidbody belonging to the crash dummy.
        ragdollBodies = GetComponentsInChildren<Rigidbody>();
    }

    private void Update()
    {
        // Prevent the driver from being ejected more than once.
        if (isEjected)
            return;

        // Keyboard: K
        bool keyboardEject =
            Keyboard.current != null &&
            Keyboard.current.kKey.wasPressedThisFrame;

        // Controller: Y (Xbox) / Triangle (PlayStation)
        bool gamepadEject =
            Gamepad.current != null &&
            Gamepad.current.buttonNorth.wasPressedThisFrame;

        if (keyboardEject || gamepadEject)
        {
            EjectDriver();
        }
    }

    public void EjectDriver()
    {
        if (isEjected)
            return;

        // Make sure the important references exist.
        if (carRigidbody == null || hipsRigidbody == null)
        {
            Debug.LogError(
                "Ejection failed: Car or Hips Rigidbody is missing."
            );
            return;
        }

        if (seatJoint == null)
        {
            Debug.LogError(
                "Ejection failed: Seat Joint is missing."
            );
            return;
        }

        isEjected = true;

        // Calculate the car's velocity at the driver's position.
        Vector3 carVelocity = carRigidbody.GetPointVelocity(
            hipsRigidbody.worldCenterOfMass
        );

        // Release the hands from the steering wheel.
        ReleaseJoint(leftHandJoint);
        ReleaseJoint(rightHandJoint);

        // Release the pelvis from the seat.
        ReleaseJoint(seatJoint);

        // Calculate the launch velocity.
        Vector3 launchVelocity =
            carRigidbody.transform.forward * forwardImpulse +
            Vector3.up * upwardImpulse;

        // Apply the launch to the entire ragdoll.
        foreach (Rigidbody body in ragdollBodies)
        {
            if (body == null || body.isKinematic)
                continue;

            // Optionally inherit some of the vehicle's movement.
            Vector3 inheritedVelocity =
                carVelocity * inheritedVelocityMultiplier;

            body.AddForce(
                launchVelocity + inheritedVelocity,
                ForceMode.VelocityChange
            );
        }

        Debug.Log(
            "BumperBattle: Driver ejected successfully!"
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
