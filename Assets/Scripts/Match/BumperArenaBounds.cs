
using UnityEngine;

public class BumperArenaBounds : MonoBehaviour
{
    [Header("Playable Area")]
    [SerializeField]
    private Vector2 playableSize = new Vector2(30f, 30f);

    [Header("Spawn Clearance")]
    [SerializeField, Min(0f)]
    private float boundaryPadding = 2f;

    [Header("Debug Visualization")]
    [SerializeField]
    private bool showBounds = true;

    [SerializeField]
    private Color boundsColor = Color.green;

    public Vector2 PlayableSize => playableSize;
    public float BoundaryPadding => boundaryPadding;

    // Returns a random horizontal position inside
    // the playable area, excluding the padded edges.
    public Vector3 GetRandomCandidate()
    {
        float halfWidth =
            Mathf.Max(0f, playableSize.x * 0.5f -
            boundaryPadding);

        float halfDepth =
            Mathf.Max(0f, playableSize.y * 0.5f -
            boundaryPadding);

        Vector3 localPosition = new Vector3(
            Random.Range(-halfWidth, halfWidth),
            0f,
            Random.Range(-halfDepth, halfDepth)
        );

        return transform.TransformPoint(localPosition);
    }

    // Checks whether a world position lies inside
    // the playable horizontal region.
    public bool Contains(Vector3 worldPosition)
    {
        Vector3 localPosition =
            transform.InverseTransformPoint(worldPosition);

        float halfWidth =
            Mathf.Max(0f, playableSize.x * 0.5f -
            boundaryPadding);

        float halfDepth =
            Mathf.Max(0f, playableSize.y * 0.5f -
            boundaryPadding);

        return
            Mathf.Abs(localPosition.x) <= halfWidth &&
            Mathf.Abs(localPosition.z) <= halfDepth;
    }

    private void OnDrawGizmos()
    {
        if (!showBounds)
            return;

        Gizmos.color = boundsColor;

        Matrix4x4 previousMatrix = Gizmos.matrix;
        Gizmos.matrix = transform.localToWorldMatrix;

        // Outer playable area.
        Gizmos.DrawWireCube(
            Vector3.zero,
            new Vector3(
                playableSize.x,
                0.1f,
                playableSize.y
            )
        );

        // Inner spawn-safe area.
        float innerWidth = Mathf.Max(
            0f,
            playableSize.x - boundaryPadding * 2f
        );

        float innerDepth = Mathf.Max(
            0f,
            playableSize.y - boundaryPadding * 2f
        );

        Gizmos.DrawWireCube(
            Vector3.zero,
            new Vector3(
                innerWidth,
                0.12f,
                innerDepth
            )
        );

        Gizmos.matrix = previousMatrix;
    }

    private void OnValidate()
    {
        playableSize.x = Mathf.Max(1f, playableSize.x);
        playableSize.y = Mathf.Max(1f, playableSize.y);

        boundaryPadding = Mathf.Max(
            0f,
            boundaryPadding
        );
    }
}
