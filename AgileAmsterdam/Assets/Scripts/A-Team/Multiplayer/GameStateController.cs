using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;

public class GameStateController : NetworkBehaviour
{
    public static GameStateController Instance;

    public enum GameState
    {
        Waiting,
        SelectingPlayer,
        QuestionActive
    }

    public readonly SyncVar<GameState> state = new SyncVar<GameState>();

    private void Awake()
    {
        Instance = this;
    }

    public override void OnStartServer()
    {
        base.OnStartServer();
        state.Value = GameState.SelectingPlayer;
    }

    [Server]
    public void SetState(GameState newState)
    {
        state.Value = newState;
    }
}