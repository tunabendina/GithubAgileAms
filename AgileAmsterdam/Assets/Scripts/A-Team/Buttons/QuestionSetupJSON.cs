using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class QuestionSetupJSON : MonoBehaviour
{
    [SerializeField] private QuestionLoaderJSON _loader;

    private QuestionJSON _currentQuestion;

    private Label _questionLabel;

    [SerializeField] private AnswerButton[] _answerButtons;

    [SerializeField] private TimerController _timerController;

    private List<QuestionJSON> _questions;

    [SerializeField] private int currentQuestionIndex = 1;
    private bool _isQuizFinished = false;

    public void Initialize(Label questionLabelElement)
    {
        _questionLabel = questionLabelElement;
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
            if (_isQuizFinished)
            {
                // Print both team scores instead of the old single _score
                _questionLabel.text = $"Quiz Finished!\nTeam 1 Score: {GameManager._instance.team1Score}\nTeam 2 Score: {GameManager._instance.team2Score}";
                return;
            }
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
        if (_isQuizFinished)
        {

            return;
        }

        currentQuestionIndex++;

        if (currentQuestionIndex > GameManager._instance._amountOfQuestions)
        {
            Debug.Log("Quiz Finished!");
            _isQuizFinished = true;

            _timerController.StopTimer();
            SetQuestionValues(); 
            QuizUIController._instance.TurnOffGame();
            return;
        }

        QuizUIController._instance.ProgressBarUpdate();

        if (_questions.Count == 0) return;

        SelectNewQuestion();
        SetQuestionValues();
        SetAnswerValues();
    }
}