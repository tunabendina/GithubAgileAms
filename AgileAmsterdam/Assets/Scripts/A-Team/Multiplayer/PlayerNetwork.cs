using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;

public class PlayerNetwork : NetworkBehaviour
{
    public readonly SyncVar<string> playerName = new SyncVar<string>();
    public readonly SyncVar<int> teamId = new SyncVar<int>();

    public override void OnStartClient()
    {
        base.OnStartClient();

        Debug.Log($"Player spawned: {playerName.Value}, Team: {teamId.Value}");
    }
}