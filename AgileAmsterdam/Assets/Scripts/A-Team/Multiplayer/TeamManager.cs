using FishNet.Object;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TeamManager : NetworkBehaviour
{
    public List<PlayerNetwork> players = new();

    public PlayerNetwork activePlayer;

    public override void OnStartServer()
    {
        InvokeRepeating(nameof(UpdateActivePlayer), 2f, 5f);
    }

    void UpdateActivePlayer()
    {
        players.Clear();
        players.AddRange(FindObjectsByType<PlayerNetwork>(FindObjectsSortMode.None));

        if (players.Count == 0) return;

        activePlayer = players[Random.Range(0, players.Count)];

        RpcSetActivePlayer(activePlayer.NetworkObject);
    }

    [ObserversRpc]
    void RpcSetActivePlayer(NetworkObject activeObj)
    {
        UIController.Instance.SetActivePlayer(activeObj);
    }
}