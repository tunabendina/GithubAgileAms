using System;

[Serializable]
public class BrainPlayerInfo
{
    public string playerName;
    public int score;
    public float distance;
    public bool canBeHelped;
    public bool isLowestScore;
    public bool isHighestScore;

    public bool justAnsweredCorrect;
    public bool justAnsweredWrong;
    public bool needsEncouragement;

    public float secondsSinceLastInteraction;
}

[Serializable]
public class BrainContextRequest
{
    public string currentState;
    public bool isMoving;
    public string currentTargetPlayerName;
    public string trigger;

    public string companionPersona;
    public string mood;
    public string currentFocusPlayerName;

    public BrainPlayerInfo[] players;
}

[Serializable]
public class CompanionDecision
{
    public string intent;
    public string targetPlayerName;
    public string utterance;
    public bool speakNow;
    public string reason;
}