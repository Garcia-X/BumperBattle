
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BumperCarKnockoutDetector : MonoBehaviour
{
    [Header("Knockout Settings")]
    [SerializeField] private bool enableKnockouts = false;

    [SerializeField] private float minimumImpactSpeed = 4f;
    [SerializeField] private float minimumImpactImpulse = 450f;

    [SerializeField, Range(0f, 1f)]
    private float minimumDirectness = 0.70f;

    [Header("References")]
    [SerializeField] private DriverEjectionController driverEjection;

    [Header("Debugging")]
    [SerializeField] private bool showCollisionLogs = true;
    [SerializeField] private float minimumLogSpeed = 0.5f;

    private Rigidbody carRigidbody;

    private class ContactData
    {
        public float strongestImpulse;
        public float speedAtStrongestImpulse;
        public float directnessAtStrongestImpulse;
        public float peakSpeed;

        public bool thisCarWasAttacker;
        public bool attackerDetermined;
    }

    private readonly Dictionary<Rigidbody, ContactData>
        activeContacts = new Dictionary<Rigidbody, ContactData>();

    private void Awake()
    {
        carRigidbody = GetComponent<Rigidbody>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        RecordCollision(collision);
    }

    private void OnCollisionStay(Collision collision)
    {
        RecordCollision(collision);
    }

    private void RecordCollision(Collision collision)
    {
        Rigidbody otherBody = collision.rigidbody;

        // Ignore collisions without another Rigidbody.
        if (otherBody == null || otherBody == carRigidbody)
            return;

        // Only process collisions between bumper cars.
        BumperCarKnockoutDetector otherDetector =
            otherBody.GetComponent<BumperCarKnockoutDetector>();

        if (otherDetector == null)
            return;

        // Create tracking data when contact begins.
        if (!activeContacts.TryGetValue(
            otherBody, out ContactData data))
        {
            data = new ContactData();
            activeContacts.Add(otherBody, data);
        }

        float relativeSpeed =
            collision.relativeVelocity.magnitude;

        float impulse =
            collision.impulse.magnitude;

        float directness = 0f;

        if (collision.contactCount > 0 &&
            relativeSpeed > 0.001f)
        {
            Vector3 relativeDirection =
                collision.relativeVelocity.normalized;

            Vector3 contactNormal =
                collision.GetContact(0).normal;

            directness = Mathf.Abs(
                Vector3.Dot(
                    relativeDirection,
                    contactNormal
                )
            );
        }

        // Determine the attacker at the first valid contact.
        if (!data.attackerDetermined &&
            collision.contactCount > 0)
        {
            Vector3 contactPoint =
                collision.GetContact(0).point;

            // Measure velocity at the actual contact point.
            Vector3 thisVelocity =
                carRigidbody.GetPointVelocity(contactPoint);

            Vector3 otherVelocity =
                otherBody.GetPointVelocity(contactPoint);

            // Direction from this car toward the other car.
            Vector3 towardOther =
                otherBody.worldCenterOfMass -
                carRigidbody.worldCenterOfMass;

            // Focus on horizontal vehicle movement.
            towardOther.y = 0f;

            if (towardOther.sqrMagnitude > 0.0001f)
            {
                towardOther.Normalize();

                // How quickly this car approaches the other.
                float thisApproachSpeed =
                    Vector3.Dot(thisVelocity, towardOther);

                // How quickly the other car approaches this one.
                float otherApproachSpeed =
                    Vector3.Dot(otherVelocity, -towardOther);

                // The car approaching more strongly is the attacker.
                data.thisCarWasAttacker =
                    thisApproachSpeed > otherApproachSpeed;

                data.attackerDetermined = true;
            }
        }

        // Record the highest relative speed.
        if (relativeSpeed > data.peakSpeed)
        {
            data.peakSpeed = relativeSpeed;
        }

        // Keep impact measurements from the same sample.
        if (impulse > data.strongestImpulse)
        {
            data.strongestImpulse = impulse;
            data.speedAtStrongestImpulse = relativeSpeed;
            data.directnessAtStrongestImpulse = directness;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        Rigidbody otherBody = collision.rigidbody;

        if (otherBody == null)
            return;

        if (!activeContacts.TryGetValue(
            otherBody, out ContactData data))
            return;

        // All thresholds must be met for a knockout.
        bool qualifiesForKnockout =
            data.speedAtStrongestImpulse >= minimumImpactSpeed &&
            data.strongestImpulse >= minimumImpactImpulse &&
            data.directnessAtStrongestImpulse >= minimumDirectness;

        // Report the completed collision.
        if (showCollisionLogs &&
            data.peakSpeed >= minimumLogSpeed)
        {
            string attackerStatus =
                data.attackerDetermined
                    ? data.thisCarWasAttacker.ToString()
                    : "Undetermined";

            Debug.Log(
                $"[BumperBattle] {name} vs {otherBody.name} | " +
                $"Peak Speed: {data.peakSpeed:F2} m/s | " +
                $"Impact Speed: {data.speedAtStrongestImpulse:F2} m/s | " +
                $"Impulse: {data.strongestImpulse:F2} N*s | " +
                $"Directness: {data.directnessAtStrongestImpulse:F2} | " +
                $"Attacker: {attackerStatus} | " +
                $"KO Qualified: {qualifiesForKnockout}",
                this
            );
        }

        // Only the defending vehicle ejects its driver.
        if (enableKnockouts &&
            qualifiesForKnockout &&
            data.attackerDetermined &&
            !data.thisCarWasAttacker &&
            driverEjection != null)
        {
            Debug.Log(
                $"[BumperBattle] Knockout triggered on {name}!",
                this
            );

            driverEjection.EjectDriver();
        }

        // Clear this contact after the cars separate.
        activeContacts.Remove(otherBody);
    }

    private void OnDisable()
    {
        activeContacts.Clear();
    }
}
