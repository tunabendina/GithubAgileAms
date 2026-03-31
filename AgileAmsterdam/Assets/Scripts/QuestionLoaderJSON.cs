using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class QuestionJSON
{
    [SerializeField] private string question;
    [SerializeField] private int correctAnswerIndex;

    public string Question => question;
    public int CorrectAnswerIndex => correctAnswerIndex;
}

[System.Serializable]
public class QuestionFile
{
    [SerializeField] private List<string> answerOptions;
    [SerializeField] private List<QuestionJSON> questions;

    public List<string> AnswerOptions => answerOptions;
    public List<QuestionJSON> Questions => questions;
}

public class QuestionLoaderJSON : MonoBehaviour
{
    [SerializeField] private QuestionFile data;

    public QuestionFile Data => data;

    public void Load()
    {
        string path = Path.Combine(Application.dataPath, "StreamingAssets/Questions.json");
        string json = File.ReadAllText(path);

        data = JsonUtility.FromJson<QuestionFile>(json);
    }
}