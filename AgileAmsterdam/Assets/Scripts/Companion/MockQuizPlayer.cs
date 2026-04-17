using UnityEngine;

public class MockQuizPlayer : MonoBehaviour
{
    [Header("Identity")]
    public string playerName { get; set; }
    public int score { get; set; } = 0;

    [HideInInspector] public float lastHelpTime = -999f;
    [HideInInspector] public float lastInteractionTime = -999f;

    [Header("Mock Event Flags")]
    public bool justAnsweredCorrect { get; set; }
    public bool justAnsweredWrong { get; set; }
    public bool needsEncouragement { get; set; }

    [Header("Debug")]
    public bool debugLogs { get; set; } = true;

    [ContextMenu("Mock/Answer Correct")]
    public void MockAnswerCorrect()
    {
        score += 1;
        justAnsweredCorrect = true;
        justAnsweredWrong = false;
        needsEncouragement = false;

        if (debugLogs)
            Debug.Log($"[MockQuizPlayer] {playerName} answered CORRECT. Score={score}");
    }

    [ContextMenu("Mock/Answer Wrong")]
    public void MockAnswerWrong()
    {
        justAnsweredCorrect = false;
        justAnsweredWrong = true;
        needsEncouragement = true;

        if (debugLogs)
            Debug.Log($"[MockQuizPlayer] {playerName} answered WRONG.");
    }

    [ContextMenu("Mock/Need Encouragement")]
    public void MockNeedEncouragement()
    {
        justAnsweredCorrect = false;
        justAnsweredWrong = false;
        needsEncouragement = true;

        if (debugLogs)
            Debug.Log($"[MockQuizPlayer] {playerName} now needs encouragement.");
    }

    [ContextMenu("Mock/Clear Flags")]
    public void ClearFlags()
    {
        justAnsweredCorrect = false;
        justAnsweredWrong = false;
        needsEncouragement = false;

        if (debugLogs)
            Debug.Log($"[MockQuizPlayer] {playerName} flags cleared.");
    }
}