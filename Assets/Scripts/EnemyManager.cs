using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    // public static EnemyManager I { get; private set; }

    // public int enemyStepIndex = 0;
    // public int enemyDiceSides = 4;
    // public int catchPushback = 3;

    // private void Awake() { I = this; }

    // public void OnGodAsleep()
    // {
    //     // spawn below player if needed; for now just set starting position
    //     enemyStepIndex = Mathf.Max(0, GameManager.I.currentStepIndex - 5);
    //     Debug.Log($"Enemy active at step {enemyStepIndex}");
    // }

    // public void ResolveRhythmOutcome(RhythmGrade grade)
    // {
    //     if (GameManager.I.wakeState != WakeState.Asleep) return;

    //     int moves = 0;
    //     if (grade == RhythmGrade.Perfect) moves = 0; // plus pushback handled in GameManager
    //     else if (grade == RhythmGrade.Good) moves = 0;
    //     else if (grade == RhythmGrade.Partial) moves = 1;
    //     else if (grade == RhythmGrade.Fail) moves = Random.Range(1, enemyDiceSides + 1);

    //     enemyStepIndex += moves;

    //     // Catch check
    //     if (enemyStepIndex >= GameManager.I.currentStepIndex)
    //     {
    //         int newPlayerStep = Mathf.Max(0, GameManager.I.currentStepIndex - catchPushback);
    //         GameManager.I.currentStepIndex = newPlayerStep;

    //         // optional: also nudge enemy back slightly to prevent chain catch
    //         enemyStepIndex = Mathf.Max(0, enemyStepIndex - 1);

    //         Debug.Log($"ENEMY CAUGHT YOU -> player to {newPlayerStep}");

    //         // If you want hard lose condition:
    //         // GameManager.I.Lose();
    //     }
    // }

    // public void OnGodWoke(int pushEnemyBack)
    // {
    //     enemyStepIndex = Mathf.Max(0, enemyStepIndex - pushEnemyBack);
    //     Debug.Log($"Enemy frozen/retreated to {enemyStepIndex}");
    // }
}
