using UnityEngine;

public class OrbitPivotDriver : MonoBehaviour
{
    [Header("References")]
    public Transform islandCenter;
    public Transform player;

    [Header("Orbit")]
    [Tooltip("Where the camera sits relative to player angle (degrees). Try 150–210.")]
    public float angleOffsetDegrees = 170f;

    [Tooltip("Higher = snappier orbit.")]
    public float yawSmooth = 6f;

    [Header("Vertical follow")]
    public float yOffset = 0.0f;     // if you want pivot slightly above player
    public float ySmooth = 6f;

    float yaw;
    float pivotY;

    void Start()
    {
        if (!islandCenter || !player)
        {
            Debug.LogError("[OrbitPivotDriver] Missing islandCenter or player.");
            enabled = false;
            return;
        }

        // Initialize
        pivotY = player.position.y + yOffset;
        yaw = ComputePlayerAngle() + angleOffsetDegrees;

        Vector3 c = islandCenter.position;
        transform.position = new Vector3(c.x, pivotY, c.z);
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
    }

    void LateUpdate()
    {
        if (!islandCenter || !player) return;

        // Keep pivot centered on island in XZ
        Vector3 c = islandCenter.position;

        // Smooth Y to track player height
        float targetY = player.position.y + yOffset;
        pivotY = Mathf.Lerp(pivotY, targetY, 1f - Mathf.Exp(-ySmooth * Time.deltaTime));
        transform.position = new Vector3(c.x, pivotY, c.z);

        // Compute yaw from player angle around island
        float targetYaw = ComputePlayerAngle() + angleOffsetDegrees;
        yaw = Mathf.LerpAngle(yaw, targetYaw, 1f - Mathf.Exp(-yawSmooth * Time.deltaTime));
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
    }

    float ComputePlayerAngle()
    {
        Vector3 v = player.position - islandCenter.position;
        v.y = 0f;

        if (v.sqrMagnitude < 0.0001f) return 0f;

        // Angle around Y axis; 0° points +Z
        return Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg;
    }
}
