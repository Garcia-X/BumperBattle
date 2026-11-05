
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class BumperCarController : MonoBehaviour
{
    [Header("Driving")]
    public float acceleration = 24f;
    public float reverseAcceleration = 15f;
    public float maxForwardSpeed = 12f;
    public float maxReverseSpeed = 5f;
    public float brakingAcceleration = 35f;
    public float turnSpeed = 135f;

    [Header("Handling")]
    public float sidewaysGrip = 5f;
    public float coastDeceleration = 2f;
    public float groundCheckDistance = 1.2f;
    public LayerMask groundLayer;

    [Header("Ground Check")]
    public Transform groundCheckPoint;

    private Rigidbody rb;
    private float throttleInput;
    private float steeringInput;
    private bool grounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        ReadInput();
    }

    private void ReadInput()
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

        throttleInput = Mathf.Abs(gamepadThrottle) >
                        Mathf.Abs(keyboardThrottle)
                        ? gamepadThrottle
                        : keyboardThrottle;

        steeringInput = Mathf.Abs(gamepadSteering) >
                        Mathf.Abs(keyboardSteering)
                        ? gamepadSteering
                        : keyboardSteering;
    }

    private void FixedUpdate()
    {
        CheckGround();

        if (!grounded)
            return;

        HandleMovement();
        HandleSteering();
        HandleSidewaysGrip();
    }

    private void CheckGround()
    {
        Vector3 origin = groundCheckPoint != null
            ? groundCheckPoint.position
            : transform.position + Vector3.up * 0.5f;

        grounded = Physics.Raycast(
            origin,
            Vector3.down,
            groundCheckDistance,
            groundLayer,
            QueryTriggerInteraction.Ignore
        );
    }

    private void HandleMovement()
    {
        Vector3 forward = Vector3.ProjectOnPlane(
            transform.forward,
            Vector3.up
        ).normalized;

        float forwardSpeed = Vector3.Dot(
            rb.linearVelocity,
            forward
        );

        if (Mathf.Abs(throttleInput) > 0.01f)
        {
            bool braking =
                (throttleInput < 0f && forwardSpeed > 0.2f) ||
                (throttleInput > 0f && forwardSpeed < -0.2f);

            float force = braking
                ? brakingAcceleration
                : throttleInput > 0f
                    ? acceleration
                    : reverseAcceleration;

            bool withinSpeedLimit =
                throttleInput > 0f
                    ? forwardSpeed < maxForwardSpeed
                    : forwardSpeed > -maxReverseSpeed;

            if (braking || withinSpeedLimit)
            {
                rb.AddForce(
                    forward * throttleInput * force,
                    ForceMode.Acceleration
                );
            }
        }
        else
        {
            rb.AddForce(
                -forward * forwardSpeed * coastDeceleration,
                ForceMode.Acceleration
            );
        }
    }

    private void HandleSteering()
    {
        Vector3 flatVelocity = Vector3.ProjectOnPlane(
            rb.linearVelocity,
            Vector3.up
        );

        float speed = flatVelocity.magnitude;

        if (speed < 0.1f)
            return;

        float forwardSpeed = Vector3.Dot(
            flatVelocity,
            transform.forward
        );

        float direction = forwardSpeed >= 0f ? 1f : -1f;

        float steeringStrength = Mathf.Clamp01(speed / 2f);

        float turnAmount =
            steeringInput *
            turnSpeed *
            steeringStrength *
            direction *
            Time.fixedDeltaTime;

        Quaternion yaw = Quaternion.AngleAxis(
            turnAmount,
            transform.up
        );

        rb.MoveRotation(rb.rotation * yaw);
    }

    private void HandleSidewaysGrip()
    {
        Vector3 sidewaysVelocity =
            transform.right *
            Vector3.Dot(
                rb.linearVelocity,
                transform.right
            );

        rb.AddForce(
            -sidewaysVelocity * sidewaysGrip,
            ForceMode.Acceleration
        );
    }
}
