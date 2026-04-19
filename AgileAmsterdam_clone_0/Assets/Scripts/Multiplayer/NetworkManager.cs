using UnityEngine;
using SocketIOClient;
using System;
using UnityEngine.UI;
using TMPro;

public class NetworkManager : MonoBehaviour
{
    private SocketIO client;
    [SerializeField] private TMP_InputField roomInput;

    async void Start()
    {
        client = new SocketIO("http://localhost:3000");

        client.OnConnected += (sender, e) =>
        {
            Debug.Log("✅ Connected to server");
        };

        client.On("roomCreated", response =>
        {
            Debug.Log("🏠 Room code: " + response.GetValue<string>());
        });

        client.On("playerJoined", response =>
        {
            Debug.Log("👤 A player joined!");
        });

        await client.ConnectAsync();
    }

    public async void CreateRoom()
    {
        await client.EmitAsync("createRoom");
    }

    public async void JoinRoom(string code)
    {
        code = roomInput.text;
        await client.EmitAsync("joinRoom", code);
    }
}