using UnityEngine;
using UnityEngine.UIElements;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using System.Collections;
using System.Collections.Generic;
using FishNet;
using FishNet.Connection;

public class GameManager : NetworkBehaviour
{
    public static GameManager _instance;

    public int team1Score;
    public int team2Score;
    public int _amountOfQuestions = 4;

    private readonly SyncVar<bool> _gameStarted = new SyncVar<bool>(false);
    
    // Track 2 active players, one per team
    private readonly SyncVar<int> _activePlayerTeam1Id = new SyncVar<int>(-1);
    private readonly SyncVar<int> _activePlayerTeam2Id = new SyncVar<int>(-1);

    private readonly SyncDictionary<int, int> _playerTeams = new SyncDictionary<int, int>();

    private void Awake()
    {
        if (_instance != null) Destroy(gameObject);
        else _instance = this;
    }

    public void StartGame()
    {
        if (!IsServerInitialized) return;

        Debug.Log("HOST started game");

        List<int> team1 = new List<int>();
        List<int> team2 = new List<int>();
        _playerTeams.Clear(); // reset teams

        // Alternate assigning players to Team 1 and Team 2
        bool flipTeam = false;

        foreach (NetworkConnection conn in InstanceFinder.ServerManager.Clients.Values)
        {
            // Skip the Host connection
            if (conn == LocalConnection)
                continue;

            if (flipTeam) 
            {
                team2.Add(conn.ClientId);
                _playerTeams[conn.ClientId] = 2; 
            }
            else 
            {
                team1.Add(conn.ClientId);
                _playerTeams[conn.ClientId] = 1;
            }
            flipTeam = !flipTeam; // Swap team assignment for the next client
        }

        // Pick one random active player for each team
        if (team1.Count > 0) _activePlayerTeam1Id.Value = team1[Random.Range(0, team1.Count)];
        if (team2.Count > 0) _activePlayerTeam2Id.Value = team2[Random.Range(0, team2.Count)];

        _gameStarted.Value = true;
        
        StartCoroutine(ApplyGameStart());
    }

    private void OnEnable() => _gameStarted.OnChange += OnGameStartedChanged;
    private void OnDisable() => _gameStarted.OnChange -= OnGameStartedChanged;

    private void OnGameStartedChanged(bool prev, bool next, bool asServer)
    {
        if (!next || asServer) return;
        StartCoroutine(ApplyGameStart());
    }

    private IEnumerator ApplyGameStart()
    {
        yield return new WaitForEndOfFrame();
        Debug.Log("Game started on client");

        if (QuizUIController._instance != null)
        {
            QuizUIController._instance._startScreen.style.display = DisplayStyle.None;
            
            
            if (IsServerInitialized)
            {
                QuizUIController._instance.HideAllScreens();
            }
            else
            {
                int myId = InstanceFinder.ClientManager.Connection.ClientId;

                int myTeam = 0;
                if (_playerTeams.ContainsKey(myId))
                {
                    myTeam = _playerTeams[myId];
                }

                if (myId == _activePlayerTeam1Id.Value || myId == _activePlayerTeam2Id.Value)
                {
                    QuizUIController._instance._assignedTeamLabel.text = $"U zit in team {myTeam}";
                    QuizUIController._instance.ShowGameScreen();
                }
                else
                {
                    QuizUIController._instance.ShowWaitingScreen(myTeam);
                }
            }
        }
    }

    [ServerRpc(RequireOwnership = false)]
    public void ServerAddScore(NetworkConnection caller = null)
    {
        if (caller == null) return;

        if (_playerTeams.TryGetValue(caller.ClientId, out int team))
        {
            if (team == 1) team1Score++;
            else if (team == 2) team2Score++;
        }
        
        ObserversUpdateScore(team1Score, team2Score);
    }

    [ObserversRpc]
    private void ObserversUpdateScore(int t1Score, int t2Score)
    {
        team1Score = t1Score;
        team2Score = t2Score;

        if (QuizUIController._instance != null)
        {
            QuizUIController._instance.UpdateScoreLabel();
        }
    }
    
    public bool IsGameStarted() => _gameStarted.Value;

    public bool IsActivePlayer(int clientId)
    {
        return clientId == _activePlayerTeam1Id.Value || clientId == _activePlayerTeam2Id.Value;
    }
}