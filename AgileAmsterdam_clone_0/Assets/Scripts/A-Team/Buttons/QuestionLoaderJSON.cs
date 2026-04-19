using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class QuestionJSON
{
    [SerializeField] private string _question;
    [SerializeField] private int _correctAnswerIndex;

    public string Question { get { return _question; } }
    public int CorrectAnswerIndex { get { return _correctAnswerIndex; } }
}

[System.Serializable]
public class QuestionFile
{
    [SerializeField] private List<string> _answerOptions;
    [SerializeField] private List<QuestionJSON> _questions;

    public List<string> AnswerOptions { get { return _answerOptions; } }
    public List<QuestionJSON> Questions { get { return _questions; } }
}

public class QuestionLoaderJSON : MonoBehaviour
{
    [SerializeField] private QuestionFile _data;

    public QuestionFile Data { get { return _data; } }

    public void Load()
    {
        string path = Path.Combine(Application.dataPath, "StreamingAssets/Questions.json");
        string json = File.ReadAllText(path);

        _data = JsonUtility.FromJson<QuestionFile>(json);
    }
}