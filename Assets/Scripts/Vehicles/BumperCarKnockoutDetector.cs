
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

    [Header("Last Recorded Impact")]
    [SerializeField] private float lastPeakSpeed;
    [SerializeField] private float lastPeakImpulse;
    [SerializeField] private float lastImpactDirectness;

    private Rigidbody carRigidbody;

    private class ContactData
    {
        public float peakSpeed;
        public float strongestImpulse;
        public float speedAtStrongestImpulse;
        public float directnessAtStrongestImpulse;

        public bool attackerDetermined;
        public bool thisCarWasAttacker;
        public bool knockoutProcessed;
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

        // Only process collisions with other bumper cars.
        if (otherBody == null || otherBody == carRigidbody)
            return;

        BumperCarKnockoutDetector otherDetector =
            otherBody.GetComponent<BumperCarKnockoutDetector>();

        if (otherDetector == null)
            return;

        // Find or create tracking data for this contact.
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

        // Determine which vehicle initiated the approach.
        // This remains an experimental gameplay rule.
        if (!data.attackerDetermined &&
            collision.contactCount > 0)
        {
            Vector3 contactPoint =
                collision.GetContact(0).point;

            Vector3 thisVelocity =
                carRigidbody.GetPointVelocity(contactPoint);

            Vector3 otherVelocity =
                otherBody.GetPointVelocity(contactPoint);

            Vector3 towardOther =
                otherBody.worldCenterOfMass -
                carRigidbody.worldCenterOfMass;

            towardOther.y = 0f;

            if (towardOther.sqrMagnitude > 0.0001f)
            {
                towardOther.Normalize();

                float thisApproachSpeed =
                    Vector3.Dot(thisVelocity, towardOther);

                float otherApproachSpeed =
                    Vector3.Dot(otherVelocity, -towardOther);

                // Require a meaningful difference so that
                // nearly equal approaches remain undetermined.
                float difference =
                    thisApproachSpeed - otherApproachSpeed;

                if (Mathf.Abs(difference) > 0.1f)
                {
                    data.thisCarWasAttacker = difference > 0f;
                    data.attackerDetermined = true;
                }
            }
        }

        // Track the highest relative speed.
        data.peakSpeed = Mathf.Max(
            data.peakSpeed,
            relativeSpeed
        );

        // Store speed and directness from the same
        // physics sample as the strongest impulse.
        if (impulse > data.strongestImpulse)
        {
            data.strongestImpulse = impulse;
            data.speedAtStrongestImpulse = relativeSpeed;
            data.directnessAtStrongestImpulse = directness;
        }

        lastPeakSpeed = data.peakSpeed;
        lastPeakImpulse = data.strongestImpulse;
        lastImpactDirectness =
            data.directnessAtStrongestImpulse;

        // Evaluate the current sample immediately.
        bool sampleQualifies =
            relativeSpeed >= minimumImpactSpeed &&
            impulse >= minimumImpactImpulse &&
            directness >= minimumDirectness;

        // Only the victim can be ejected.
        bool isVictim =
            data.attackerDetermined &&
            !data.thisCarWasAttacker;

        if (!enableKnockouts ||
            !sampleQualifies ||
            !isVictim ||
            data.knockoutProcessed ||
            driverEjection == null ||
            driverEjection.IsEjected)
        {
            return;
        }

        // Mark this contact before triggering ejection.
        data.knockoutProcessed = true;

        // Direction from the attacking car toward this car.
        Vector3 launchDirection =
            carRigidbody.worldCenterOfMass -
            otherBody.worldCenterOfMass;

        launchDirection.y = 0f;

        if (launchDirection.sqrMagnitude < 0.001f)
        {
            launchDirection =
                carRigidbody.transform.forward;
        }

        launchDirection.Normalize();

        Debug.Log(
            $"[BumperBattle] IMMEDIATE KNOCKOUT on {name}! " +
            $"Speed: {relativeSpeed:F2} m/s | " +
            $"Impulse: {impulse:F2} N*s | " +
            $"Directness: {directness:F2}",
            this
        );

        driverEjection.EjectDriverInDirection(
            launchDirection
        );
    }

    private void OnCollisionExit(Collision collision)
    {
        Rigidbody otherBody = collision.rigidbody;

        if (otherBody == null)
            return;

        if (!activeContacts.TryGetValue(
            otherBody, out ContactData data))
        {
            return;
        }

        bool qualifiesForKnockout =
            data.speedAtStrongestImpulse >= minimumImpactSpeed &&
            data.strongestImpulse >= minimumImpactImpulse &&
            data.directnessAtStrongestImpulse >= minimumDirectness;

        if (showCollisionLogs &&
            data.peakSpeed >= minimumLogSpeed)
        {
            string attackerStatus =
                data.attackerDetermined
                    ? data.thisCarWasAttacker.ToString()
                    : "Undetermined";

            Debug.Log(
                $"[BumperBattle Collision] " +
                $"{name} vs {otherBody.name} | " +
                $"Peak Speed: {data.peakSpeed:F2} m/s | " +
                $"Impact Speed: {data.speedAtStrongestImpulse:F2} m/s | " +
                $"Impulse: {data.strongestImpulse:F2} N*s | " +
                $"Directness: {data.directnessAtStrongestImpulse:F2} | " +
                $"Attacker: {attackerStatus} | " +
                $"KO Qualified: {qualifiesForKnockout}",
                this
            );
        }

        activeContacts.Remove(otherBody);
    }

    private void OnDisable()
    {
        activeContacts.Clear();
    }
}
