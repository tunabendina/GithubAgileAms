using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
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
    public VisualElement _startScreen;
    private Button _startButton;
    private VisualElement _gameScreen;
    private Button _startHostButton;
    private Button _startClientButton;
    private VisualElement _waitingRoot;
    private Label _waitingLabel;
    public Label _assignedTeamLabel;

    [SerializeField] UIDocument _progressBarUI;
    public static QuizUIController _instance;
    private TimerController _timerController;

    private TextField _joinCodeInputField;
    public Label _hostJoinCodeDisplay; // Add a Label to your GameScreen/StartScreen to show the host their code!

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
        _gameScreen = _root.Q<VisualElement>("GameScreen");
        _waitingRoot = _root.Q<VisualElement>("WaitingScreen");
        _startScreen = _root.Q<VisualElement>("StartScreen");
        _startButton = _startScreen.Q<Button>("StartButton");
        _startHostButton = _startScreen.Q<Button>("StartHostButton");
        _startClientButton = _startScreen.Q<Button>("StartClientButton");
        _assignedTeamLabel = _gameScreen.Q<Label>("TeamLabel");

        _startButton.style.display = DisplayStyle.None;
        _startButton.clicked += GameManager._instance.StartGame;

        // Grab the input field (used to be IPInputField, let's rename it inside UI Builder if you want)
        _joinCodeInputField = _startScreen.Q<TextField>("IPInputField");

        // Example: A label you can put at the top of the screen to say "Room Code: XXXXXX"
        _hostJoinCodeDisplay = _root.Q<Label>("RoomCodeLabel");
        if (_hostJoinCodeDisplay != null)
            _hostJoinCodeDisplay.text = "";

        var starter = FindFirstObjectByType<TestStart>();
        _startHostButton.clicked += () =>
        {
            _startButton.style.display = DisplayStyle.Flex;
            starter.StartHost(); // Starts the Relay cloud setup!
        };

        _startClientButton.clicked += () =>
        {
            _startButton.style.display = DisplayStyle.None;

            string joinCode = _joinCodeInputField != null ? _joinCodeInputField.value : "";
            starter.StartClient(joinCode); // Connect via Relay Setup!
        };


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

        _waitingLabel = _waitingRoot.Q<Label>("WaitingLabel");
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
            // Show scores for both teams
            _scoreLabel.text = $"Team 1 Score: {GameManager._instance.team1Score} | Team 2 Score: {GameManager._instance.team2Score}";
        }
    }

    public void TurnOffGame()
    {
        if (_timerController != null)
            _timerController.StopTimer();

        foreach (var button in uiButtons)
        {
            if (button != null)
                button.style.visibility = Visibility.Hidden;
        }
    }

    public void ShowWaitingScreen(int assignedTeamNumber = 0)
    {
        _gameScreen.style.display = DisplayStyle.None;
        _waitingRoot.style.display = DisplayStyle.Flex;

        // Update the label text 
        if (_waitingLabel != null && assignedTeamNumber > 0)
        {
            _waitingLabel.text = $"U zit in team {assignedTeamNumber}.\n Wachten op uw teamgenoot om te antwoorden...";
        }
    }

    // Add this public method to toggle the game screen on
    public void ShowGameScreen()
    {
        _gameScreen.style.display = DisplayStyle.Flex;
    }

    public void HideAllScreens()
    {
        _gameScreen.style.display = DisplayStyle.None;
        _waitingRoot.style.display = DisplayStyle.None;
    }

    // Call this from TestStart to show the Host what the magic code is
    public void ShowJoinCode(string code)
    {
        if (_hostJoinCodeDisplay != null)
        {
            _hostJoinCodeDisplay.text = "ROOM CODE: " + code;
        }
    }
}


