using System;

[Serializable]
public class BrainPlayerInfo
{
    public string playerName { get; set; }
    public int score { get; set; }
    public float distance { get; set; }
    public bool canBeHelped { get; set; }
    public bool isLowestScore { get; set; }
    public bool isHighestScore { get; set; }

    public bool justAnsweredCorrect { get; set; }
    public bool justAnsweredWrong { get; set; }
    public bool needsEncouragement { get; set; }

    public float secondsSinceLastInteraction { get; set; }
}

[Serializable]
public class BrainContextRequest
{
    public string currentState { get; set; }
    public bool isMoving { get; set; }
    public string currentTargetPlayerName { get; set; }
    public string trigger { get; set; }

    public string companionPersona { get; set; }
    public string mood { get; set; }
    public string currentFocusPlayerName { get; set; }

    public BrainPlayerInfo[] players { get; set; }
}

[Serializable]
public class CompanionDecision
{
    public string intent { get; set; }
    public string targetPlayerName { get; set; }
    public string utterance { get; set; }
    public bool speakNow { get; set; }
    public string reason { get; set; }
}