using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class QuizUIController : MonoBehaviour
{
    [SerializeField] private QuestionSetupJSON _questionSetupScript;
    [SerializeField] private List<AnswerButton> _answerButtonScripts;
    private ProgressBar _progressBar;
    private Image _correctCheckMark;
    private Image _incorrectXMark;
    private Label _questionLabel;
    private Label _scoreLabel;
    private UIDocument _mainUIDocument;
    private VisualElement _root;
    private List<Button> uiButtons;


    [SerializeField] UIDocument _progressBarUI;
    public static QuizUIController _instance;
    private TimerController _timerController;



    private void Awake()
    {

        if (_instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            _instance = this;
        }

        _mainUIDocument = GetComponent<UIDocument>();
        _root = _mainUIDocument.rootVisualElement;


        _questionLabel = _root.Q<Label>("QuestionLabel");
        if (_questionSetupScript != null && _questionLabel != null)
        {
            _questionSetupScript.Initialize(_questionLabel);
        }

        uiButtons = new List<Button>
        {
            _root.Q<Button>("AButton"),
            _root.Q<Button>("BButton"),
            _root.Q<Button>("CButton"),
            _root.Q<Button>("DButton"),
            _root.Q<Button>("EButton")
        };

        for (int i = 0; i < _answerButtonScripts.Count && i < uiButtons.Count; i++)
        {
            if (_answerButtonScripts[i] != null && uiButtons[i] != null)
            {
                _answerButtonScripts[i].Initialize(uiButtons[i]);
            }
        }

        _correctCheckMark = _root.Q<Image>("CorrectImage");
        _incorrectXMark = _root.Q<Image>("WrongImage");
        _scoreLabel = _root.Q<Label>("ScoreLabel");

        _progressBar = _progressBarUI.rootVisualElement.Q<ProgressBar>("QuestionProgress");
        _progressBar.lowValue = 1;
        _progressBar.highValue = GameManager._instance._amountOfQuestions;
        _progressBar.value = _progressBar.lowValue;
        _progressBar.title = $"{_progressBar.value} / {GameManager._instance._amountOfQuestions}";

        _timerController = FindFirstObjectByType<TimerController>();
    }

    public void ProgressBarUpdate()
    {
       if (_progressBar != null)
        {
            _progressBar.value += 1;

            _progressBar.title = $"{_progressBar.value} / {GameManager._instance._amountOfQuestions}";
        }
    }
    
    public IEnumerator ShowMark(bool correct)
    {
        if (correct)
        {
            if (_correctCheckMark != null)
            {
                _questionLabel.visible = false; 
                _correctCheckMark.style.visibility = Visibility.Visible;
                
                yield return new WaitForSeconds(1f);
                
                _correctCheckMark.style.visibility = Visibility.Hidden; 
                _questionLabel.visible = true; 
            }
        }
        else
        {
            if (_incorrectXMark != null)
            {
                _questionLabel.visible = false; 
                _incorrectXMark.style.visibility = Visibility.Visible; 
                
                yield return new WaitForSeconds(1f);
                
                _incorrectXMark.style.visibility = Visibility.Hidden; 
                _questionLabel.visible = true; 
            }
        }
    }

    public void UpdateScoreLabel()
    {
        if (_scoreLabel != null)
        {
            _scoreLabel.text = $"Score: {GameManager._instance._score}";
        }
    }

    public void TurnOffGame()
    {        
        if (_timerController != null)
            _timerController.StopTimer();

        foreach(var button in uiButtons)
        {
            if (button != null)
                button.style.visibility = Visibility.Hidden;
        }
    }
}


