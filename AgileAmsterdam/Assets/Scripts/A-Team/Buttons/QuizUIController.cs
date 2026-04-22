using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public class QuizUIController : MonoBehaviour
{
    public static QuizUIController _instance;

    [SerializeField] private QuestionSetupJSON _questionSetupScript;
    [SerializeField] private UIDocument uiDocument;
    [SerializeField] private TestStart testStartNetwork; // Drag your TestStart script here in the Inspector!

    private List<AnswerButton> _answerButtonScripts;
    private ProgressBar _progressBar;
    private Image _correctCheckMark;
    private Image _incorrectXMark;
    private Label _questionLabel;
    private Label _scoreLabel;
    private VisualElement _root;
    private List<Button> uiButtons;
    public VisualElement _startScreen;
    private Button _startButton;
    private VisualElement _gameScreen;
    private VisualElement _waitingRoot;
    private Label _waitingLabel;
    public Label _assignedTeamLabel;

    [SerializeField] UIDocument _progressBarUI;
    private TimerController _timerController;

    private TextField _joinCodeInputField;
    private Button _joinButton;
    private Button _hostButton;
    private Label _codeDisplayLabel; // to show the code to the host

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

        _root = uiDocument.rootVisualElement;
        _gameScreen = _root.Q<VisualElement>("GameScreen");
        _waitingRoot = _root.Q<VisualElement>("WaitingScreen");
        _startScreen = _root.Q<VisualElement>("StartScreen");
        _startButton = _startScreen.Q<Button>("StartButton");
        _assignedTeamLabel = _gameScreen.Q<Label>("TeamLabel");

        _startButton.style.display = DisplayStyle.None;
        _startButton.clicked += GameManager._instance.StartGame;

        // Grab the input field (used to be IPInputField, let's rename it inside UI Builder if you want)
        _joinCodeInputField = _startScreen.Q<TextField>("joinCodeInputField");

        // Example: A label you can put at the top of the screen to say "Room Code: XXXXXX"
        _codeDisplayLabel = _root.Q<Label>("RoomCodeLabel");
        if (_codeDisplayLabel != null)
            _codeDisplayLabel.text = "";

        var starter = FindFirstObjectByType<TestStart>();
        _hostButton.clicked += () =>
        {
            _startButton.style.display = DisplayStyle.Flex;
            starter.StartHost(); // Starts the Relay cloud setup!
        };

        _joinButton.clicked += () =>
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

    private void OnEnable()
    {
        // 1. Find the elements by their names in UI Builder
        _joinCodeInputField = _root.Q<TextField>("JoinCodeInput");
        _joinButton = _root.Q<Button>("JoinButton");
        _hostButton = _root.Q<Button>("HostButton");
        _codeDisplayLabel = _root.Q<Label>("CodeDisplayLabel");

        // 2. Bind the UI clicks to the network script
        if (_hostButton != null)
        {
            _hostButton.clicked += () => testStartNetwork.StartHost();
        }

        if (_joinButton != null)
        {
            _joinButton.clicked += OnJoinClicked;
        }
    }

    private void OnDisable()
    {
        // Unbind to prevent errors if the UI is destroyed
        if (_hostButton != null) _hostButton.clicked -= testStartNetwork.StartHost;
        if (_joinButton != null) _joinButton.clicked -= OnJoinClicked;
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
        if (_codeDisplayLabel != null)
        {
            _codeDisplayLabel.text = "Share this code: " + code;
        }
    }

    // 3. THIS IS WHERE YOU USE THE TEXT FIELD
    private void OnJoinClicked()
    {
        if (_joinCodeInputField != null && !string.IsNullOrEmpty(_joinCodeInputField.value))
        {
            // Read what the player typed in UI Toolkit
            string typedCode = _joinCodeInputField.value;

            // Pass it into your TestStart script!
            testStartNetwork.StartClient(typedCode);
        }
        else
        {
            Debug.LogWarning("Player clicked join but the text field was empty!");
        }
    }
}


