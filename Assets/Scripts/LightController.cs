using System.Collections;
using UnityEngine;

public class LightController : MonoBehaviour
{
    public static LightController I { get; private set; }

    public Light godLight;

    public float onTime = 1.2f;
    public float offTime = 0.6f;

    public bool IsLightOn { get; private set; }

    private void Awake() => I = this;

    private void Start()
    {
        StartCoroutine(Cycle());
    }

    IEnumerator Cycle()
    {
        while (true)
        {
            SetLight(true);
            yield return new WaitForSeconds(onTime);

            SetLight(false);
            yield return new WaitForSeconds(offTime);
        }
    }

    void SetLight(bool on)
    {
        IsLightOn = on;
        if (godLight) godLight.enabled = on;
    }
}
