
using System.Collections.Generic;
using UnityEngine;

public class BumperDynamicSpawnManager : MonoBehaviour
{
    [Header("Arena")]
    [SerializeField]
    private BumperArenaBounds arenaBounds;

    [Header("Candidate Generation")]
    [SerializeField, Range(10, 200)]
    private int candidateAttempts = 60;

    [SerializeField, Range(1, 10)]
    private int topCandidateCount = 5;

    [Header("Ground Detection")]
    [SerializeField]
    private LayerMask groundLayers;

    [SerializeField]
    private float raycastStartHeight = 15f;

    [SerializeField]
    private float raycastDistance = 40f;

    [SerializeField, Range(0f, 1f)]
    private float minimumGroundNormal = 0.85f;

    [Header("Vehicle Clearance")]
    [SerializeField]
    private LayerMask blockingLayers;

    [SerializeField]
    private Vector3 vehicleHalfExtents =
        new Vector3(1.5f, 1.2f, 1.8f);

    [SerializeField]
    private float clearanceCenterHeight = 1.2f;

    [SerializeField]
    private float vehicleSpawnHeight = 0.5f;

    [Header("Player Separation")]
    [SerializeField]
    private float minimumPlayerDistance = 5f;

    [Header("Predictive Safety")]
    [SerializeField]
    private bool enableVelocityPrediction = true;

    [SerializeField, Range(0.1f, 5f)]
    private float predictionTime = 1.5f;

    [SerializeField, Min(0f)]
    private float predictedPathClearance = 4f;

    [SerializeField, Min(0f)]
    private float predictionVelocityThreshold = 0.5f;

    [Header("Spawn Orientation")]
    [SerializeField, Range(4, 16)]
    private int directionCount = 8;

    [SerializeField, Min(0.5f)]
    private float minimumForwardClearance = 6f;

    [SerializeField, Min(0.5f)]
    private float preferredForwardClearance = 10f;

    [SerializeField, Min(0.1f)]
    private float forwardCorridorHalfWidth = 1.5f;

    [SerializeField, Min(0.1f)]
    private float forwardCorridorHalfHeight = 1f;

    [SerializeField, Min(0f)]
    private float centerFacingPreference = 0.1f;

    [Header("Vehicle Orientation Correction")]
    [Tooltip(
        "Yaw offset between the network prefab root's " +
        "forward direction and the car's physical front. " +
        "Use 180 if the car faces backward relative to root +Z."
    )]
    [SerializeField]
    private float vehicleForwardOffset = 180f;

    [Header("Safety Scoring")]
    [SerializeField]
    private float distanceScoreWeight = 0.40f;

    [SerializeField]
    private float predictionScoreWeight = 0.25f;

    [SerializeField]
    private float boundaryScoreWeight = 0.10f;

    [SerializeField]
    private float forwardScoreWeight = 0.20f;

    [SerializeField]
    private float randomScoreWeight = 0.05f;

    [Header("Debugging")]
    [SerializeField]
    private bool showDebugGizmos = false;

    [SerializeField]
    private bool showSpawnLogs = true;

    private readonly List<SpawnCandidate> validCandidates =
        new List<SpawnCandidate>();

    private readonly List<Vector3> reservedPositions =
        new List<Vector3>();

    private Vector3 lastSelectedPosition;
    private Quaternion lastSelectedRotation;
    private Quaternion lastSelectedPhysicalRotation;

    private bool hasSelectedPosition;

    private struct SpawnCandidate
    {
        public Vector3 position;
        public Quaternion rotation;
        public Quaternion physicalRotation;
        public float score;
        public float forwardClearance;
    }

    private void Awake()
    {
        FindArenaBounds();
    }

    private bool FindArenaBounds()
    {
        if (arenaBounds == null)
        {
            arenaBounds =
                FindAnyObjectByType<BumperArenaBounds>();
        }

        return arenaBounds != null;
    }

    public bool TryFindSafeSpawn(
        out Vector3 spawnPosition,
        out Quaternion spawnRotation)
    {
        spawnPosition = Vector3.zero;
        spawnRotation = Quaternion.identity;

        if (!FindArenaBounds())
        {
            Debug.LogError(
                "[BumperBattle Spawn] Arena bounds missing.",
                this
            );

            return false;
        }

        validCandidates.Clear();
        hasSelectedPosition = false;

        // Cache active vehicles once per search.
        BumperCarController[] activeCars =
            FindObjectsByType<BumperCarController>(
                FindObjectsInactive.Exclude
            );

        for (int i = 0; i < candidateAttempts; i++)
        {
            Vector3 candidate =
                arenaBounds.GetRandomCandidate();

            if (!TryFindGround(
                candidate,
                out Vector3 groundPosition))
            {
                continue;
            }

            Vector3 position =
                groundPosition +
                Vector3.up * vehicleSpawnHeight;

            if (!arenaBounds.Contains(position))
                continue;

            if (!HasPlayerClearance(
                position,
                activeCars))
            {
                continue;
            }

            if (enableVelocityPrediction &&
                !HasPredictedPathClearance(
                    position,
                    activeCars))
            {
                continue;
            }

            // Find a safe PHYSICAL driving direction.
            if (!TryFindSafeOrientation(
                groundPosition,
                position,
                activeCars,
                out Quaternion physicalRotation,
                out float forwardClearance))
            {
                continue;
            }

            // Convert the physical direction into the
            // rotation required by the network prefab root.
            //
            // Example:
            // If the car's physical front is opposite
            // the prefab root's +Z, offset = 180 degrees.
            Quaternion rootRotation =
                physicalRotation *
                Quaternion.Euler(
                    0f,
                    -vehicleForwardOffset,
                    0f
                );

            float score =
                CalculateSafetyScore(
                    position,
                    activeCars,
                    forwardClearance
                );

            validCandidates.Add(new SpawnCandidate
            {
                position = position,
                rotation = rootRotation,
                physicalRotation = physicalRotation,
                score = score,
                forwardClearance = forwardClearance
            });
        }

        if (validCandidates.Count == 0)
        {
            if (showSpawnLogs)
            {
                Debug.LogWarning(
                    "[BumperBattle Spawn] " +
                    "No valid safe spawn locations found.",
                    this
                );
            }

            return false;
        }

        validCandidates.Sort(
            (a, b) => b.score.CompareTo(a.score)
        );

        int selectionCount = Mathf.Min(
            topCandidateCount,
            validCandidates.Count
        );

        SpawnCandidate selected =
            validCandidates[
                Random.Range(0, selectionCount)
            ];

        spawnPosition = selected.position;
        spawnRotation = selected.rotation;

        lastSelectedPosition = spawnPosition;
        lastSelectedRotation = spawnRotation;
        lastSelectedPhysicalRotation =
            selected.physicalRotation;

        hasSelectedPosition = true;

        if (showSpawnLogs)
        {
            Debug.Log(
                "[BumperBattle Spawn] " +
                $"Selected: {spawnPosition} | " +
                $"Physical Heading: " +
                $"{selected.physicalRotation.eulerAngles.y:F1} | " +
                $"Root Heading: " +
                $"{spawnRotation.eulerAngles.y:F1} | " +
                $"Forward Clearance: " +
                $"{selected.forwardClearance:F1}m | " +
                $"Valid: {validCandidates.Count} | " +
                $"Score: {selected.score:F2} | " +
                $"Prediction: {enableVelocityPrediction}",
                this
            );
        }

        return true;
    }

    private bool TryFindGround(
        Vector3 candidate,
        out Vector3 groundPosition)
    {
        groundPosition = Vector3.zero;

        Vector3 origin =
            candidate +
            Vector3.up * raycastStartHeight;

        if (!Physics.Raycast(
            origin,
            Vector3.down,
            out RaycastHit hit,
            raycastDistance,
            groundLayers,
            QueryTriggerInteraction.Ignore))
        {
            return false;
        }

        if (Vector3.Dot(
            hit.normal,
            Vector3.up) < minimumGroundNormal)
        {
            return false;
        }

        groundPosition = hit.point;

        return true;
    }

    private bool HasObstacleClearance(
        Vector3 groundPosition,
        Quaternion physicalRotation)
    {
        Vector3 center =
            groundPosition +
            Vector3.up * clearanceCenterHeight;

        return !Physics.CheckBox(
            center,
            vehicleHalfExtents,
            physicalRotation,
            blockingLayers,
            QueryTriggerInteraction.Ignore
        );
    }

    private bool TryFindSafeOrientation(
        Vector3 groundPosition,
        Vector3 spawnPosition,
        BumperCarController[] activeCars,
        out Quaternion bestRotation,
        out float bestClearance)
    {
        bestRotation = Quaternion.identity;
        bestClearance = 0f;

        float bestScore = float.NegativeInfinity;
        bool found = false;

        float randomOffset =
            Random.Range(0f, 360f);

        Vector3 toCenter =
            arenaBounds.transform.position -
            spawnPosition;

        toCenter.y = 0f;

        if (toCenter.sqrMagnitude > 0.001f)
            toCenter.Normalize();

        for (int i = 0; i < directionCount; i++)
        {
            float angle =
                randomOffset +
                i * (360f / directionCount);

            // This is the intended physical direction
            // of the bumper car's front.
            Quaternion physicalRotation =
                Quaternion.Euler(0f, angle, 0f);

            // Validate the vehicle's occupied space.
            if (!HasObstacleClearance(
                groundPosition,
                physicalRotation))
            {
                continue;
            }

            float clearance =
                MeasureForwardClearance(
                    groundPosition,
                    spawnPosition,
                    physicalRotation,
                    activeCars
                );

            if (clearance < minimumForwardClearance)
                continue;

            Vector3 physicalForward =
                physicalRotation * Vector3.forward;

            float forwardScore =
                Mathf.Clamp01(
                    clearance /
                    preferredForwardClearance
                );

            float centerScore =
                toCenter.sqrMagnitude > 0.001f
                    ? Mathf.Max(
                        0f,
                        Vector3.Dot(
                            physicalForward,
                            toCenter
                        )
                    )
                    : 0f;

            float score =
                forwardScore +
                centerScore * centerFacingPreference;

            if (score > bestScore)
            {
                bestScore = score;
                bestRotation = physicalRotation;
                bestClearance = clearance;
                found = true;
            }
        }

        return found;
    }

    private float MeasureForwardClearance(
        Vector3 groundPosition,
        Vector3 spawnPosition,
        Quaternion physicalRotation,
        BumperCarController[] activeCars)
    {
        Vector3 forward =
            physicalRotation * Vector3.forward;

        float available =
            preferredForwardClearance;

        float frontOffset =
            vehicleHalfExtents.z;

        Vector3 corridorOrigin =
            groundPosition +
            Vector3.up * clearanceCenterHeight +
            forward * frontOffset;

        Vector3 corridorHalfExtents =
            new Vector3(
                forwardCorridorHalfWidth,
                forwardCorridorHalfHeight,
                0.1f
            );

        // Check walls, pillars and vehicle colliders.
        if (Physics.BoxCast(
            corridorOrigin,
            corridorHalfExtents,
            forward,
            out RaycastHit hit,
            physicalRotation,
            preferredForwardClearance,
            blockingLayers,
            QueryTriggerInteraction.Ignore))
        {
            available =
                Mathf.Min(
                    available,
                    hit.distance
                );
        }

        // Check the playable boundary.
        const float sampleStep = 0.25f;

        for (float distance = sampleStep;
             distance <= preferredForwardClearance;
             distance += sampleStep)
        {
            Vector3 sample =
                spawnPosition +
                forward * (frontOffset + distance);

            if (!arenaBounds.Contains(sample))
            {
                available = Mathf.Min(
                    available,
                    Mathf.Max(
                        0f,
                        distance - sampleStep
                    )
                );

                break;
            }
        }

        // Check existing vehicles.
        foreach (BumperCarController car in activeCars)
        {
            if (car == null ||
                !car.gameObject.activeInHierarchy)
            {
                continue;
            }

            Rigidbody body =
                car.GetComponent<Rigidbody>();

            Vector3 carPosition =
                body != null
                    ? body.position
                    : car.transform.position;

            Vector3 relative =
                carPosition - spawnPosition;

            relative.y = 0f;

            float forwardDistance =
                Vector3.Dot(
                    relative,
                    forward
                );

            float sidewaysDistance =
                Mathf.Abs(
                    Vector3.Dot(
                        relative,
                        physicalRotation * Vector3.right
                    )
                );

            if (forwardDistance > frontOffset &&
                sidewaysDistance <
                    forwardCorridorHalfWidth +
                    vehicleHalfExtents.x)
            {
                available = Mathf.Min(
                    available,
                    Mathf.Max(
                        0f,
                        forwardDistance -
                        frontOffset -
                        vehicleHalfExtents.z
                    )
                );
            }

            if (!enableVelocityPrediction ||
                body == null)
            {
                continue;
            }

            Vector3 velocity =
                body.linearVelocity;

            velocity.y = 0f;

            if (velocity.magnitude <
                predictionVelocityThreshold)
            {
                continue;
            }

            Vector3 future =
                carPosition +
                velocity * predictionTime;

            float pathDistance =
                DistanceToHorizontalSegment(
                    spawnPosition,
                    carPosition,
                    future
                );

            if (pathDistance <
                predictedPathClearance)
            {
                available = 0f;
            }
        }

        return Mathf.Clamp(
            available,
            0f,
            preferredForwardClearance
        );
    }

    private bool HasPlayerClearance(
        Vector3 position,
        BumperCarController[] activeCars)
    {
        foreach (BumperCarController car in activeCars)
        {
            if (car == null ||
                !car.gameObject.activeInHierarchy)
            {
                continue;
            }

            if (HorizontalDistance(
                position,
                car.transform.position) <
                minimumPlayerDistance)
            {
                return false;
            }
        }

        foreach (Vector3 reserved in reservedPositions)
        {
            if (HorizontalDistance(
                position,
                reserved) <
                minimumPlayerDistance)
            {
                return false;
            }
        }

        return true;
    }

    private bool HasPredictedPathClearance(
        Vector3 position,
        BumperCarController[] activeCars)
    {
        foreach (BumperCarController car in activeCars)
        {
            if (car == null ||
                !car.gameObject.activeInHierarchy)
            {
                continue;
            }

            Rigidbody body =
                car.GetComponent<Rigidbody>();

            if (body == null)
                continue;

            Vector3 velocity =
                body.linearVelocity;

            velocity.y = 0f;

            if (velocity.magnitude <
                predictionVelocityThreshold)
            {
                continue;
            }

            Vector3 future =
                body.position +
                velocity * predictionTime;

            if (DistanceToHorizontalSegment(
                position,
                body.position,
                future) <
                predictedPathClearance)
            {
                return false;
            }
        }

        return true;
    }

    private float CalculateSafetyScore(
        Vector3 position,
        BumperCarController[] activeCars,
        float forwardClearance)
    {
        float nearestPlayerDistance = 30f;
        float nearestPathDistance = 30f;

        foreach (BumperCarController car in activeCars)
        {
            if (car == null ||
                !car.gameObject.activeInHierarchy)
            {
                continue;
            }

            Rigidbody body =
                car.GetComponent<Rigidbody>();

            Vector3 carPosition =
                body != null
                    ? body.position
                    : car.transform.position;

            nearestPlayerDistance = Mathf.Min(
                nearestPlayerDistance,
                HorizontalDistance(
                    position,
                    carPosition
                )
            );

            if (!enableVelocityPrediction ||
                body == null)
            {
                continue;
            }

            Vector3 velocity =
                body.linearVelocity;

            velocity.y = 0f;

            if (velocity.magnitude <
                predictionVelocityThreshold)
            {
                continue;
            }

            Vector3 future =
                carPosition +
                velocity * predictionTime;

            nearestPathDistance = Mathf.Min(
                nearestPathDistance,
                DistanceToHorizontalSegment(
                    position,
                    carPosition,
                    future
                )
            );
        }

        foreach (Vector3 reserved in reservedPositions)
        {
            nearestPlayerDistance = Mathf.Min(
                nearestPlayerDistance,
                HorizontalDistance(
                    position,
                    reserved
                )
            );
        }

        float distanceScore =
            Mathf.Clamp01(
                nearestPlayerDistance / 30f
            );

        float predictionScore =
            Mathf.Clamp01(
                nearestPathDistance / 15f
            );

        float boundaryScore =
            CalculateBoundaryScore(position);

        float forwardScore =
            Mathf.Clamp01(
                forwardClearance /
                preferredForwardClearance
            );

        float randomScore =
            Random.value;

        float totalWeight =
            distanceScoreWeight +
            predictionScoreWeight +
            boundaryScoreWeight +
            forwardScoreWeight +
            randomScoreWeight;

        if (totalWeight <= 0.0001f)
            return randomScore;

        return (
            distanceScore * distanceScoreWeight +
            predictionScore * predictionScoreWeight +
            boundaryScore * boundaryScoreWeight +
            forwardScore * forwardScoreWeight +
            randomScore * randomScoreWeight
        ) / totalWeight;
    }

    private float CalculateBoundaryScore(
        Vector3 position)
    {
        Vector3 local =
            arenaBounds.transform.InverseTransformPoint(
                position
            );

        Vector2 size =
            arenaBounds.PlayableSize;

        float halfWidth = Mathf.Max(
            0f,
            size.x * 0.5f -
            arenaBounds.BoundaryPadding
        );

        float halfDepth = Mathf.Max(
            0f,
            size.y * 0.5f -
            arenaBounds.BoundaryPadding
        );

        float xClearance =
            halfWidth - Mathf.Abs(local.x);

        float zClearance =
            halfDepth - Mathf.Abs(local.z);

        float nearestBoundary =
            Mathf.Max(
                0f,
                Mathf.Min(
                    xClearance,
                    zClearance
                )
            );

        return Mathf.Clamp01(
            nearestBoundary / 8f
        );
    }

    private float HorizontalDistance(
        Vector3 a,
        Vector3 b)
    {
        a.y = 0f;
        b.y = 0f;

        return Vector3.Distance(a, b);
    }

    private float DistanceToHorizontalSegment(
        Vector3 point,
        Vector3 start,
        Vector3 end)
    {
        point.y = 0f;
        start.y = 0f;
        end.y = 0f;

        Vector3 segment =
            end - start;

        float lengthSquared =
            segment.sqrMagnitude;

        if (lengthSquared < 0.0001f)
            return Vector3.Distance(
                point,
                start
            );

        float t = Mathf.Clamp01(
            Vector3.Dot(
                point - start,
                segment
            ) / lengthSquared
        );

        Vector3 closestPoint =
            start + segment * t;

        return Vector3.Distance(
            point,
            closestPoint
        );
    }

    public void ReserveSpawn(Vector3 position)
    {
        reservedPositions.Add(position);
    }

    public void ReleaseSpawn(Vector3 position)
    {
        for (int i = reservedPositions.Count - 1;
             i >= 0;
             i--)
        {
            if (Vector3.Distance(
                reservedPositions[i],
                position) < 0.1f)
            {
                reservedPositions.RemoveAt(i);
                return;
            }
        }
    }

    public void ClearReservations()
    {
        reservedPositions.Clear();
    }

    [ContextMenu("Test Dynamic Spawn")]
    private void TestDynamicSpawn()
    {
        if (!FindArenaBounds())
        {
            Debug.LogError(
                "[BumperBattle Spawn Test] " +
                "Arena bounds missing.",
                this
            );

            return;
        }

        if (TryFindSafeSpawn(
            out Vector3 position,
            out Quaternion rotation))
        {
            Debug.Log(
                "[BumperBattle Spawn Test] " +
                $"Valid: {position} | " +
                $"Root Rotation: {rotation.eulerAngles}",
                this
            );
        }
    }

    private void OnDrawGizmos()
    {
        if (!showDebugGizmos ||
            !hasSelectedPosition)
        {
            return;
        }

        Gizmos.color = Color.green;

        Gizmos.DrawWireSphere(
            lastSelectedPosition,
            0.75f
        );

        // Green arrow = physical front of the car.
        Gizmos.DrawRay(
            lastSelectedPosition,
            lastSelectedPhysicalRotation *
            Vector3.forward * 3f
        );

        // Blue arrow = network prefab root forward.
        Gizmos.color = Color.blue;

        Gizmos.DrawRay(
            lastSelectedPosition,
            lastSelectedRotation *
            Vector3.forward * 2f
        );
    }

    private void OnValidate()
    {
        candidateAttempts =
            Mathf.Clamp(candidateAttempts, 10, 200);

        topCandidateCount =
            Mathf.Clamp(topCandidateCount, 1, 10);

        directionCount =
            Mathf.Clamp(directionCount, 4, 16);

        raycastStartHeight =
            Mathf.Max(0.1f, raycastStartHeight);

        raycastDistance =
            Mathf.Max(0.1f, raycastDistance);

        vehicleHalfExtents = new Vector3(
            Mathf.Max(0.1f, vehicleHalfExtents.x),
            Mathf.Max(0.1f, vehicleHalfExtents.y),
            Mathf.Max(0.1f, vehicleHalfExtents.z)
        );

        clearanceCenterHeight =
            Mathf.Max(0f, clearanceCenterHeight);

        minimumPlayerDistance =
            Mathf.Max(0f, minimumPlayerDistance);

        predictionTime =
            Mathf.Max(0.1f, predictionTime);

        predictedPathClearance =
            Mathf.Max(0f, predictedPathClearance);

        predictionVelocityThreshold =
            Mathf.Max(0f, predictionVelocityThreshold);

        minimumForwardClearance =
            Mathf.Max(0.5f, minimumForwardClearance);

        preferredForwardClearance =
            Mathf.Max(
                minimumForwardClearance,
                preferredForwardClearance
            );

        forwardCorridorHalfWidth =
            Mathf.Max(0.1f, forwardCorridorHalfWidth);

        forwardCorridorHalfHeight =
            Mathf.Max(0.1f, forwardCorridorHalfHeight);

        centerFacingPreference =
            Mathf.Max(0f, centerFacingPreference);

        vehicleForwardOffset =
            Mathf.Repeat(vehicleForwardOffset, 360f);

        distanceScoreWeight =
            Mathf.Max(0f, distanceScoreWeight);

        predictionScoreWeight =
            Mathf.Max(0f, predictionScoreWeight);

        boundaryScoreWeight =
            Mathf.Max(0f, boundaryScoreWeight);

        forwardScoreWeight =
            Mathf.Max(0f, forwardScoreWeight);

        randomScoreWeight =
            Mathf.Max(0f, randomScoreWeight);
    }
}
