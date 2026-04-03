using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class QuestionSetupJSON : MonoBehaviour
{
    [SerializeField] private QuestionLoaderJSON _loader;

    private QuestionJSON _currentQuestion;

    [SerializeField] private TextMeshProUGUI _questionText;
    [SerializeField] private AnswerButton[] _answerButtons;

    private List<QuestionJSON> _questions;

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
    }

    private void SetQuestionValues()
    {
        _questionText.text = _currentQuestion.Question;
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

    public void NextQuestion()
    {
        if (_questions.Count == 0) return;

        SelectNewQuestion();
        SetQuestionValues();
        SetAnswerValues();
    }
}