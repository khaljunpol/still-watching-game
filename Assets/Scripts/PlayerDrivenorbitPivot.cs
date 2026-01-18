using UnityEngine;

public class PlayerDrivenOrbitPivot : MonoBehaviour
{
    [Header("References")]
    public Transform islandCenter;
    public Transform player;

    [Header("Orbit")]
    public float angleOffsetDegrees = 170f;     // where the camera sits relative to player angle
    public float angleSmoothTime = 0.25f;

    float _angleVel;
    float _currentYaw;

    void Start()
    {
        if (!islandCenter || !player)
        {
            Debug.LogError("[PlayerDrivenOrbitPivot] Missing references.");
            enabled = false;
            return;
        }

        // Lock pivot to center
        transform.position = islandCenter.position;

        _currentYaw = ComputePlayerAngle() + angleOffsetDegrees;
        transform.rotation = Quaternion.Euler(0f, _currentYaw, 0f);
    }

    void LateUpdate()
    {
        transform.position = islandCenter.position;

        float targetYaw = ComputePlayerAngle() + angleOffsetDegrees;
        _currentYaw = Mathf.SmoothDampAngle(_currentYaw, targetYaw, ref _angleVel, angleSmoothTime);

        transform.rotation = Quaternion.Euler(0f, _currentYaw, 0f);
    }

    float ComputePlayerAngle()
    {
        Vector3 toPlayer = player.position - islandCenter.position;
        toPlayer.y = 0f;
        if (toPlayer.sqrMagnitude < 0.0001f) return 0f;

        return Mathf.Atan2(toPlayer.x, toPlayer.z) * Mathf.Rad2Deg; // 0 = +Z
    }
}
