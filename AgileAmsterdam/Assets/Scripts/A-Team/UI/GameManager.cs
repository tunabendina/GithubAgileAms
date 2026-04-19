using UnityEngine;
using UnityEngine.UIElements;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using System.Collections;

public class GameManager : NetworkBehaviour
{
    public static GameManager _instance;

    public int _score;
    public int _amountOfQuestions = 4;

    // Updated to use SyncVar<bool> as per FishNet's new API
    private readonly SyncVar<bool> gameStarted = new SyncVar<bool>(false);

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
    }

    public void StartGame()
    {
        //if (!IsServerInitialized) return;

        Debug.Log("HOST started game");
        gameStarted.Value = true;
    }

    private void OnEnable()
    {
        gameStarted.OnChange += OnGameStartedChanged;
    }

    private void OnDisable()
    {
        gameStarted.OnChange -= OnGameStartedChanged;
    }

    private void OnGameStartedChanged(bool prev, bool next, bool asServer)
    {
        if (!next) return;

        StartCoroutine(ApplyGameStart());
    }

    private IEnumerator ApplyGameStart()
    {
        // wait 1 frame so UI Toolkit is ready
        yield return null;

        Debug.Log("Game started on client");

        if (QuizUIController._instance != null)
        {
            // First hide the start screen sync logic
            QuizUIController._instance._startScreen.style.display = DisplayStyle.None;
            
            // Prevent the Host/Server from playing the game
            if (IsServerInitialized)
            {
                // Show the waiting screen on the Host
                QuizUIController._instance.ShowWaitingScreen();
            }
            else
            {
                // Display the game screen on all connected clients
                QuizUIController._instance.ShowGameScreen();
            }
        }
        else
        {
            Debug.LogError("QuizUIController not found!");
        }
    }


    public void SetActivePlayer(NetworkObject activePlayer)
    {
        bool isMe = activePlayer.IsOwner;

        if (isMe)
        {
            StartGame();
        }
        else
        {
            QuizUIController._instance.ShowWaitingScreen();
        }
    }
    public bool IsGameStarted()
    {
        return gameStarted.Value;
    }
}