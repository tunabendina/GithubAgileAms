using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class QuestionSetupJSON : MonoBehaviour
{
    [SerializeField] private QuestionLoaderJSON _loader;

    private QuestionJSON _currentQuestion;

    // This is now mapped to a UI Toolkit Label instead of TextMeshPro
    private Label _questionLabel;

    [SerializeField] private AnswerButton[] _answerButtons;

    // Add a serialized field for TimerController
    [SerializeField] private TimerController _timerController;

    private List<QuestionJSON> _questions;

    [SerializeField] private int currentQuestionIndex = 1;
    private bool _isQuizFinished = false;

    // Called by the QuizUIController to link the UI Element to this script
    public void Initialize(Label questionLabelElement)
    {
        _questionLabel = questionLabelElement;

        // If the question was already selected before Initialize was called, update the label now
        if (_currentQuestion != null && _questionLabel != null)
        {
            _questionLabel.text = _currentQuestion.Question;
        }
    }

    private void Start()
    {
        _loader.Load();

        _questions = new List<QuestionJSON>(_loader.Data.Questions);

        SelectNewQuestion();
        SetQuestionValues();
        SetAnswerValues();

    }

    private void SelectNewQuestion()
    {
        int randomIndex = Random.Range(0, _questions.Count);
        _currentQuestion = _questions[randomIndex];
        _questions.RemoveAt(randomIndex);
        _timerController.StartTimer();
    }

    private void SetQuestionValues()
    {
        if (_questionLabel != null)
        {
            _questionLabel.text = _currentQuestion.Question;
        }
    }

    private void SetAnswerValues()
    {
        for (int i = 0; i < _answerButtons.Length; i++)
        {
            bool isCorrect = (i == _currentQuestion.CorrectAnswerIndex);

            _answerButtons[i].SetIsCorrect(isCorrect);
            _answerButtons[i].SetAnswerText(_loader.Data.AnswerOptions[i]);
        }
    }

    private void Update()
    {
        if (_timerController.IsFinished && !_isQuizFinished)
        {
            NextQuestion();
        }
    }

    public void NextQuestion()
    {
       if(_isQuizFinished) return;
        currentQuestionIndex++;
        QuizUIController._instance.ProgressBarUpdate();

        if (currentQuestionIndex >= GameManager._instance._amountOfQuestions)
        {
            Debug.Log("Quiz Finished!");
            _isQuizFinished = true;
            return;
        }

        if (_questions.Count == 0) return;

        SelectNewQuestion();
        SetQuestionValues();
        SetAnswerValues();
    }
}