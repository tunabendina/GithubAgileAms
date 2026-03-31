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
    [SerializeField] private QuestionSetup_JSON _questionSetup;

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


            // Generate a new question
            _questionSetup.NextQuestion();
    }
}