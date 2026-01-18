using UnityEngine;

public class CameraTargetController : MonoBehaviour
{
    public Transform islandCenter;
    public Transform player;

    [Header("Vertical Tracking")]
    public float yOffset = 1.5f;
    public float ySmooth = 6f;

    [Header("Orbit")]
    public float angleOffsetDegrees = 170f;
    public float orbitSmooth = 6f;

    float currentYaw;

    void Start()
    {
        if (!islandCenter || !player)
        {
            Debug.LogError("CameraTargetController missing references");
            enabled = false;
            return;
        }

        currentYaw = ComputeStepAngle() + angleOffsetDegrees;
    }

    void LateUpdate()
    {
        // --- POSITION ---
        Vector3 center = islandCenter.position;
        float targetY = player.position.y + yOffset;

        float smoothY = Mathf.Lerp(
            transform.position.y,
            targetY,
            1f - Mathf.Exp(-ySmooth * Time.deltaTime)
        );

        transform.position = new Vector3(center.x, smoothY, center.z);

        // --- ROTATION (this replaces LookAt) ---
        float targetYaw = ComputeStepAngle() + angleOffsetDegrees;
        currentYaw = Mathf.LerpAngle(
            currentYaw,
            targetYaw,
            1f - Mathf.Exp(-orbitSmooth * Time.deltaTime)
        );

        transform.rotation = Quaternion.Euler(0f, currentYaw, 0f);
    }

    float ComputeStepAngle()
    {
        int i = Mathf.Clamp(GameManager.I.currentStepIndex, 0, StepManager.I.steps.Length - 1);

        Vector3 p = StepManager.I.steps[i].position;
        Vector3 v = p - islandCenter.position;
        v.y = 0f;

        if (v.sqrMagnitude < 0.0001f) return 0f;
        return Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg;
    }

}
