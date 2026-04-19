using UnityEngine;
using UnityEngine.UIElements;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using System.Collections;
using System.Collections.Generic;
using FishNet; // Need FishNet for InstanceFinder

public class GameManager : NetworkBehaviour
{
    public static GameManager _instance;

    public int _score;
    public int _amountOfQuestions = 4;

    // Updated to use SyncVar<bool> as per FishNet's new API
    private readonly SyncVar<bool> gameStarted = new SyncVar<bool>(false);
    
    // Save the Connection ID of the player randomly chosen to play
    private readonly SyncVar<int> activePlayerId = new SyncVar<int>(-1);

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
        // Only run this logic natively on the server/host
        if (!IsServerInitialized) return;

        Debug.Log("HOST started game");

        List<int> validClients = new List<int>();

        // Gather all connected clients, but skip the Host's connection
        foreach (var conn in InstanceFinder.ServerManager.Clients.Values)
        {
            if (InstanceFinder.ClientManager.Connection != null && conn.ClientId == InstanceFinder.ClientManager.Connection.ClientId)
                continue;

            validClients.Add(conn.ClientId);
        }

        if (validClients.Count > 0)
        {
            // Pick a random valid client to be the active player
            activePlayerId.Value = validClients[Random.Range(0, validClients.Count)];
        }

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
            
            // Prevent the Host/Server from seeing any game or waiting UI
            if (IsServerInitialized)
            {
                // Host literally sees nothing
                QuizUIController._instance.HideAllScreens();
            }
            else
            {
                // Display the game screen only for the randomly chosen active player
                if (InstanceFinder.ClientManager.Connection.ClientId == activePlayerId.Value)
                {
                    QuizUIController._instance.ShowGameScreen();
                }
                else
                {
                    QuizUIController._instance.ShowWaitingScreen();
                }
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

    // A helper getter for the timer to know who is playing
    public int GetActivePlayerId()
    {
        return activePlayerId.Value;
    }
}