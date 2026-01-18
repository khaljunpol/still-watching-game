using UnityEngine;

public enum RhythmGrade { Perfect, Good, Partial, Fail }

public class RhythmManager : MonoBehaviour
{
    // public static RhythmManager I { get; private set; }

    // [Header("Rhythm")]
    // public int beatsPerSequence = 8;
    // public float beatInterval = 0.6f;     // total sequence ~4.8s
    // public float perfectWindow = 0.08f;
    // public float goodWindow = 0.16f;

    // private int beatIndex;
    // private float nextBeatTime;
    // private int perfectCount, goodCount, missCount;
    // private bool running;

    // private void Awake() { I = this; }

    // public void StartRhythm()
    // {
    //     beatIndex = 0;
    //     perfectCount = goodCount = missCount = 0;
    //     running = true;
    //     nextBeatTime = Time.time + 0.25f; // small lead-in
    //     Debug.Log("Rhythm started");
    // }

    // private void Update()
    // {
    //     if (!running) return;

    //     // Advance beats
    //     if (Time.time >= nextBeatTime + goodWindow)
    //     {
    //         // missed this beat
    //         missCount++;
    //         beatIndex++;
    //         nextBeatTime += beatInterval;

    //         if (beatIndex >= beatsPerSequence)
    //             EndSequence();
    //     }
    // }

    // public void OnInputPressed()
    // {
    //     if (!running) return;

    //     float dt = Mathf.Abs(Time.time - nextBeatTime);

    //     if (dt <= perfectWindow) perfectCount++;
    //     else if (dt <= goodWindow) goodCount++;
    //     else missCount++;

    //     beatIndex++;
    //     nextBeatTime += beatInterval;

    //     if (beatIndex >= beatsPerSequence)
    //         EndSequence();
    // }

    // private void EndSequence()
    // {
    //     running = false;

    //     RhythmGrade grade = ComputeGrade();
    //     Debug.Log($"Rhythm result: {grade} (P{perfectCount} G{goodCount} M{missCount})");

    //     GameManager.I.OnRhythmResult(grade);
    // }

    // private RhythmGrade ComputeGrade()
    // {
    //     // quick jam grading
    //     if (missCount == 0 && perfectCount >= beatsPerSequence / 2) return RhythmGrade.Perfect;
    //     if (missCount <= 2) return RhythmGrade.Good;
    //     if (missCount <= 4) return RhythmGrade.Partial;
    //     return RhythmGrade.Fail;
    // }
}
