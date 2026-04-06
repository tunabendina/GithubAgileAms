// This script is for the buttons the answers will go on

using UnityEngine;
using UnityEngine.UIElements;

public class AnswerButton : MonoBehaviour
{
    private bool _isCorrect;
    private Button _uiButton; 

    // To make it ask a new question after the first question
    [SerializeField] private QuestionSetupJSON _questionSetup;

    private string _answerText;

    // Called by the UI controller to match this script with a UI Toolkit button
    public void Initialize(Button buttonElement)
    {
        _uiButton = buttonElement;
        
        // Register the click event
        _uiButton.clicked += OnClick;

        // Immediately apply the text if it was set before Initialize was called
        if(!string.IsNullOrEmpty(_answerText))
        {
            _uiButton.text = _answerText;
        }
    }

    public void SetAnswerText(string newText)
    {
        _answerText = newText; // Save the text

        if (_uiButton != null)
        {
            _uiButton.text = _answerText;
        }
    }

    public void SetIsCorrect(bool newBool)
    {
        _isCorrect = newBool;
    }

    private void OnClick()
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

    private void OnDisable()
    {
        // Always unregister events to prevent memory leaks in UI Toolkit
        if (_uiButton != null)
        {
            _uiButton.clicked -= OnClick;
        }
    }
}