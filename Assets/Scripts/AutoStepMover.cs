using System.Collections;
using UnityEngine;

public class AutoStepMover : MonoBehaviour
{
    public static AutoStepMover I { get; private set; }

    public float stepMoveTime = 0.25f;
    public float stepPauseTime = 0.05f;
    public AnimationCurve ease = AnimationCurve.EaseInOut(0, 0, 1, 1);

    Coroutine routine;

    private void Awake() => I = this;

    public void SnapToStep(int stepIndex)
    {
        transform.position = StepManager.I.GetPos(stepIndex);
        transform.rotation = StepManager.I.GetRot(stepIndex);
    }

    public void StartAutoMove(int stepsToAttempt)
    {
        StopAutoMove();
        routine = StartCoroutine(MoveRoutine(stepsToAttempt));
    }

    public void StopAutoMove()
    {
        if (routine != null) StopCoroutine(routine);
        routine = null;
    }

    IEnumerator MoveRoutine(int stepsToAttempt)
    {
        while (stepsToAttempt > 0 && GameManager.I.phase == GamePhase.Moving)
        {
            // Wait for light ON (your rule)
            while (!LightController.I.IsLightOn && GameManager.I.phase == GamePhase.Moving)
                yield return null;

            if (GameManager.I.phase != GamePhase.Moving) yield break;

            int next = GameManager.I.currentStepIndex + 1;
            if (next >= StepManager.I.Count) yield break;

            yield return LerpToStep(next);

            // Claim only if light is ON at arrival
            if (LightController.I.IsLightOn)
            {
                GameManager.I.OnStepClaimed(next);
                stepsToAttempt--;
            }

            yield return new WaitForSeconds(stepPauseTime);
        }
    }

    IEnumerator LerpToStep(int stepIndex)
    {
        Vector3 a = transform.position;
        Quaternion ra = transform.rotation;

        Vector3 b = StepManager.I.GetPos(stepIndex);
        Quaternion rb = StepManager.I.GetRot(stepIndex);

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.001f, stepMoveTime);
            float e = ease.Evaluate(Mathf.Clamp01(t));
            transform.position = Vector3.Lerp(a, b, e);
            transform.rotation = Quaternion.Slerp(ra, rb, e);
            yield return null;
        }
    }
}
