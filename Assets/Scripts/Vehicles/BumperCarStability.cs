
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BumperCarStability : MonoBehaviour
{
    [Header("Center of Mass")]
    [SerializeField] private Transform centerOfMassPoint;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (centerOfMassPoint != null)
        {
            rb.centerOfMass =
                transform.InverseTransformPoint(
                    centerOfMassPoint.position
                );
        }
    }
}
