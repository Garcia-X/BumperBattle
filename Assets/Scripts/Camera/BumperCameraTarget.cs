
using UnityEngine;

public class BumperCameraTarget : MonoBehaviour
{
    public Transform targetCar;

    [Header("Follow")]
    public float positionSmoothness = 8f;
    public float rotationSmoothness = 2.5f;
    public float heightOffset = 0.7f;

    private void LateUpdate()
    {
        if (targetCar == null)
            return;

        Vector3 desiredPosition =
            targetCar.position +
            Vector3.up * heightOffset;

        float positionT =
            1f - Mathf.Exp(
                -positionSmoothness * Time.deltaTime
            );

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            positionT
        );

        // Follow only horizontal heading.
        // Ignore vehicle pitch and roll.
        Vector3 flatForward = Vector3.ProjectOnPlane(
            targetCar.forward,
            Vector3.up
        );

        if (flatForward.sqrMagnitude < 0.001f)
            return;

        Quaternion desiredRotation =
            Quaternion.LookRotation(
                flatForward.normalized,
                Vector3.up
            );

        float rotationT =
            1f - Mathf.Exp(
                -rotationSmoothness * Time.deltaTime
            );

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            desiredRotation,
            rotationT
        );
    }
}
