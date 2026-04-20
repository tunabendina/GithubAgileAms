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

 
    public void Initialize(Button buttonElement)
    {
        _uiButton = buttonElement;
        

        _uiButton.clicked += OnClick;


        if(!string.IsNullOrEmpty(_answerText))
        {
            _uiButton.text = _answerText;
        }
    }

    public void SetAnswerText(string newText)
    {
        _answerText = newText;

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
            
            // Tell the network server to update the score for everyone
            GameManager._instance.ServerAddScore();
            
            // REMOVED: GameManager._instance._score++;
            // REMOVED: QuizUIController._instance.UpdateScoreLabel();
        }
        else
        {
            Debug.Log("WRONG ANSWER");
        }

        StartCoroutine(QuizUIController._instance.ShowMark(_isCorrect));

        // Generate a new question
        _questionSetup.NextQuestion();
    }

    private void OnDisable()
    {
        if (_uiButton != null)
        {
            _uiButton.clicked -= OnClick;
        }
    }
}