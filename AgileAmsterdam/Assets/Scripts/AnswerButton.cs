// This script is for the buttons the answers will go on

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class AnswerButton : MonoBehaviour
{
    private bool _isCorrect;
    [SerializeField] private TextMeshProUGUI _answerText;

    // To make it ask a new question after the first question
    [SerializeField] private QuestionSetup _questionSetup;

    public void SetAnswerText(string newText)
    {
        _answerText.text = newText;
    }

    public void SetIsCorrect(bool newBool)
    {
        _isCorrect = newBool;
    }

    public void OnClick()
    {
        if(_isCorrect)
        {
            Debug.Log("CORRECT ANSWER");
        }
        else
        {
            Debug.Log("WRONG ANSWER");
        }

        // Get the next question if there are more in the list
        if (_questionSetup.questions.Count > 0)
        {
            // Generate a new question
            _questionSetup.Start();
        }
    }
}