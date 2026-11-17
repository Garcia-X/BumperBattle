
using UnityEngine;
using Unity.Cinemachine;

public class BumperCarCameraSpawner : MonoBehaviour
{
    [Header("Camera Rig Prefab")]
    [SerializeField]
    private GameObject cameraRigPrefab;

    [Header("Vehicle")]
    [SerializeField]
    private Transform targetCar;

    [Header("Local Player")]
    [SerializeField]
    private bool spawnCameraForThisCar = true;

    private GameObject spawnedCameraRig;

    private void Start()
    {
        if (!spawnCameraForThisCar)
            return;

        SpawnCamera();
    }

    public void SpawnCamera()
    {
        // Prevent duplicate cameras.
        if (spawnedCameraRig != null)
            return;

        if (cameraRigPrefab == null || targetCar == null)
        {
            Debug.LogError(
                "BumperCarCameraSpawner: Missing camera rig prefab or target car.",
                this
            );
            return;
        }

        // Create a camera rig for this vehicle.
        spawnedCameraRig = Instantiate(
            cameraRigPrefab,
            targetCar.position,
            Quaternion.identity
        );

        // Find the camera target controller.
        BumperCameraTarget cameraTarget =
            spawnedCameraRig.GetComponentInChildren
                <BumperCameraTarget>(true);

        // Find the Cinemachine camera.
        CinemachineCamera cinemachineCamera =
            spawnedCameraRig.GetComponentInChildren
                <CinemachineCamera>(true);

        if (cameraTarget == null || cinemachineCamera == null)
        {
            Debug.LogError(
                "BumperCarCameraSpawner: Camera rig is missing required components.",
                this
            );

            Destroy(spawnedCameraRig);
            spawnedCameraRig = null;
            return;
        }

        // Assign the correct vehicle.
        cameraTarget.SetTarget(targetCar);

        // Tell Cinemachine to track our follow target.
        cinemachineCamera.Follow = cameraTarget.transform;

        Debug.Log(
            $"BumperBattle: Camera spawned for {targetCar.name}",
            this
        );
    }

    private void OnDestroy()
    {
        if (spawnedCameraRig != null)
        {
            Destroy(spawnedCameraRig);
        }
    }
}
