
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;

[RequireComponent(typeof(Rigidbody))]
public class BumperCarKnockoutDetector : MonoBehaviour
{
    [Header("Knockout Settings")]
    [SerializeField] private bool enableKnockouts = true;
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
    private BumperNetworkPlayer networkPlayer;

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

        networkPlayer =
            GetComponentInParent<BumperNetworkPlayer>();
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
        // Networked collision decisions belong to the host.
        if (networkPlayer != null)
        {
            if (!networkPlayer.IsSpawned ||
                !networkPlayer.IsServer)
                return;
        }
        else if (NetworkManager.Singleton != null &&
                 NetworkManager.Singleton.IsListening &&
                 !NetworkManager.Singleton.IsServer)
        {
            return;
        }

        Rigidbody otherBody = collision.rigidbody;

        if (otherBody == null || otherBody == carRigidbody)
            return;

        BumperCarKnockoutDetector otherDetector =
            otherBody.GetComponent<BumperCarKnockoutDetector>();

        if (otherDetector == null)
            return;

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

            Vector3 normal =
                collision.GetContact(0).normal;

            directness = Mathf.Abs(
                Vector3.Dot(relativeDirection, normal)
            );
        }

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

                float thisApproach =
                    Vector3.Dot(thisVelocity, towardOther);

                float otherApproach =
                    Vector3.Dot(otherVelocity, -towardOther);

                float difference =
                    thisApproach - otherApproach;

                if (Mathf.Abs(difference) > 0.1f)
                {
                    data.thisCarWasAttacker =
                        difference > 0f;

                    data.attackerDetermined = true;
                }
            }
        }

        data.peakSpeed = Mathf.Max(
            data.peakSpeed,
            relativeSpeed
        );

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

        bool qualifies =
            relativeSpeed >= minimumImpactSpeed &&
            impulse >= minimumImpactImpulse &&
            directness >= minimumDirectness;

        bool isVictim =
            data.attackerDetermined &&
            !data.thisCarWasAttacker;

        if (!enableKnockouts ||
            !qualifies ||
            !isVictim ||
            data.knockoutProcessed ||
            driverEjection == null ||
            driverEjection.IsEjected)
        {
            return;
        }

        Vector3 launchDirection =
            carRigidbody.worldCenterOfMass -
            otherBody.worldCenterOfMass;

        launchDirection.y = 0f;

        if (launchDirection.sqrMagnitude < 0.001f)
            launchDirection = carRigidbody.transform.forward;

        launchDirection.Normalize();

        data.knockoutProcessed = true;

        Debug.Log(
            $"[BumperBattle] SERVER KNOCKOUT | " +
            $"Victim: {name} | " +
            $"Speed: {relativeSpeed:F2} | " +
            $"Impulse: {impulse:F2} | " +
            $"Directness: {directness:F2}",
            this
        );

        if (networkPlayer != null)
        {
            networkPlayer.TriggerNetworkKnockout(
                launchDirection
            );
        }
        else
        {
            // Preserve offline knockout functionality.
            driverEjection.EjectDriverInDirection(
                launchDirection
            );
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

        if (showCollisionLogs &&
            data.peakSpeed >= minimumLogSpeed)
        {
            Debug.Log(
                $"[BumperBattle Collision] " +
                $"{name} vs {otherBody.name} | " +
                $"Peak Speed: {data.peakSpeed:F2} | " +
                $"Impulse: {data.strongestImpulse:F2} | " +
                $"Directness: " +
                $"{data.directnessAtStrongestImpulse:F2}",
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
