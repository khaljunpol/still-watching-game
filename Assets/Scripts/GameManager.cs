using UnityEngine;
using UnityEngine.InputSystem;

public enum GamePhase { Planning, Moving, AsleepRhythm, End }
public enum WakeState { Awake, Drowsy, Asleep }

public class GameManager : MonoBehaviour
{
    public static GameManager I { get; private set; }

    public int startingDiceSides = 6;

    public GamePhase phase = GamePhase.Planning;
    public int currentStepIndex = 0;
    public int moveBudget = 0;
    public int diceSides;

    public int totalSteps => StepManager.I != null ? StepManager.I.Count : 0;

    private void Awake()
    {
        I = this;
        diceSides = startingDiceSides;
    }

    private void Start()
    {
        // Snap player to step 0 for clean testing
        AutoStepMover.I.SnapToStep(0);
        phase = GamePhase.Planning;
        Debug.Log("Phase -> Planning");
    }

    private void Update()
    {
        if (phase == GamePhase.Planning && Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            RollDice();
        }
    }


    public void RollDice()
    {
        if (phase != GamePhase.Planning) return;

        int roll = Random.Range(1, diceSides + 1);
        moveBudget = roll;

        phase = GamePhase.Moving;
        Debug.Log($"Phase -> Moving | Rolled D{diceSides}={roll}");

        AutoStepMover.I.StartAutoMove(moveBudget);
    }

    public void OnStepClaimed(int newStepIndex)
    {
        if (phase != GamePhase.Moving) return;

        currentStepIndex = newStepIndex;
        moveBudget = Mathf.Max(0, moveBudget - 1);

        Debug.Log($"Claimed step {currentStepIndex} | Budget now {moveBudget}");

        if (currentStepIndex >= totalSteps - 1)
        {
            phase = GamePhase.End;
            AutoStepMover.I.StopAutoMove();
            Debug.Log("WIN (movement test)");
            return;
        }

        if (moveBudget <= 0)
        {
            phase = GamePhase.Planning;
            Debug.Log("Phase -> Planning");
        }
    }
}
