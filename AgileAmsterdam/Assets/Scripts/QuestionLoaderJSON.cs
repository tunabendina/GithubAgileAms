using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class QuestionJSON
{
    public string question;
    public int correctAnswerIndex;
}

[System.Serializable]
public class QuestionFile
{
    public List<string> answerOptions;
    public List<QuestionJSON> questions;
}

public class QuestionLoaderJSON : MonoBehaviour
{
    public QuestionFile data;

    public void Load()
    {
        string path = Path.Combine(Application.dataPath, "StreamingAssets/Questions.json");
        string json = File.ReadAllText(path);

        data = JsonUtility.FromJson<QuestionFile>(json);
    }
}