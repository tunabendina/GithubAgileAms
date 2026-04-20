using UnityEngine;
using UnityEngine.UIElements;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using System.Collections;
using System.Collections.Generic;
using FishNet;
using FishNet.Connection; // Needed for passing NetworkConnection

public class GameManager : NetworkBehaviour
{
    public static GameManager _instance;

    public int team1Score;
    public int team2Score;
    public int _amountOfQuestions = 4;

    private readonly SyncVar<bool> gameStarted = new SyncVar<bool>(false);
    
    // Track 2 active players, one per team
    private readonly SyncVar<int> activePlayerTeam1Id = new SyncVar<int>(-1);
    private readonly SyncVar<int> activePlayerTeam2Id = new SyncVar<int>(-1);

    // Change this from a regular Dictionary to a SyncDictionary!
    private readonly SyncDictionary<int, int> playerTeams = new SyncDictionary<int, int>();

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
        playerTeams.Clear(); // reset teams

        // Alternate assigning players to Team 1 and Team 2
        bool flipTeam = false;

        foreach (var conn in InstanceFinder.ServerManager.Clients.Values)
        {
            // Skip the Host connection
            if (InstanceFinder.ClientManager.Connection != null && conn.ClientId == InstanceFinder.ClientManager.Connection.ClientId)
                continue;

            if (flipTeam) 
            {
                team2.Add(conn.ClientId);
                playerTeams[conn.ClientId] = 2; // Save mapping for score checks later
            }
            else 
            {
                team1.Add(conn.ClientId);
                playerTeams[conn.ClientId] = 1;
            }
            flipTeam = !flipTeam; // Swap team assignment for the next client
        }

        // Pick one random active player for each team
        if (team1.Count > 0) activePlayerTeam1Id.Value = team1[Random.Range(0, team1.Count)];
        if (team2.Count > 0) activePlayerTeam2Id.Value = team2[Random.Range(0, team2.Count)];

        gameStarted.Value = true;
        
        StartCoroutine(ApplyGameStart());
    }

    private void OnEnable() => gameStarted.OnChange += OnGameStartedChanged;
    private void OnDisable() => gameStarted.OnChange -= OnGameStartedChanged;

    private void OnGameStartedChanged(bool prev, bool next, bool asServer)
    {
        if (!next || asServer) return;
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
                int myId = InstanceFinder.ClientManager.Connection.ClientId;

                // Map out what team the current player is on using the SyncDictionary
                int myTeam = 0;
                if (playerTeams.ContainsKey(myId))
                {
                    myTeam = playerTeams[myId];
                }

                // Show the game UI if this client is the active player for EITHER team
                if (myId == activePlayerTeam1Id.Value || myId == activePlayerTeam2Id.Value)
                {
                    QuizUIController._instance._assignedTeamLabel.text = $"You are on Team {myTeam}";
                    QuizUIController._instance.ShowGameScreen();
                }
                else
                {
                    // Pass the team number to the waiting screen!
                    QuizUIController._instance.ShowWaitingScreen(myTeam);
                }
            }
        }
    }

    // Server score handler takes 'NetworkConnection' as a parameter automatically populated by FishNet
    [ServerRpc(RequireOwnership = false)]
    public void ServerAddScore(NetworkConnection caller = null)
    {
        if (caller == null) return;

        // Check which team the caller is assigned to
        if (playerTeams.TryGetValue(caller.ClientId, out int team))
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
    
    public bool IsGameStarted() => gameStarted.Value;

    // Check if the given client ID is the active player for either Team 1 or Team 2
    public bool IsActivePlayer(int clientId)
    {
        return clientId == activePlayerTeam1Id.Value || clientId == activePlayerTeam2Id.Value;
    }
}