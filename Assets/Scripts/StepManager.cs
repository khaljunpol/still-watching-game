using UnityEngine;

public class StepManager : MonoBehaviour
{
    public static StepManager I { get; private set; }

    public Transform[] steps;

    private void Awake()
    {
        I = this;

        // Auto-fill if not assigned
        if (steps == null || steps.Length == 0)
        {
            int n = transform.childCount;
            steps = new Transform[n];
            for (int i = 0; i < n; i++)
                steps[i] = transform.GetChild(i);
        }
    }

    public int Count => steps.Length;

    public Vector3 GetPos(int index) => steps[index].position;
    public Quaternion GetRot(int index) => steps[index].rotation;
}
