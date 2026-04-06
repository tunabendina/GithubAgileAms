using UnityEngine;
using NativeWebSocket;

public class NetworkManager : MonoBehaviour
{
    WebSocket websocket;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    async void Start()
    {
        websocket = new WebSocket("ws://localhost:3000/socket.io/?EIO=4&transport=websocket");

        websocket.OnOpen += () =>
        {
            Debug.Log("Connection open!");
        };

        websocket.OnMessage += (bytes) =>
        {
            Debug.Log("Message: " + System.Text.Encoding.UTF8.GetString(bytes));
        };

        websocket.OnError += (e) =>
        {
            Debug.Log("Error! " + e);
        };

        websocket.OnClose += (e) =>
        {
            Debug.Log("Connection closed!");
        };

        await websocket.Connect();
    }


    // Update is called once per frame
    async void Update()
    {
#if !UNITY_WEBGL || UNITY_EDITOR
        if (websocket.State == WebSocketState.Open)
        {
            await websocket.SendText("Hello, Server!");
        }
#endif
    }

    public async void SendMessageToServer(string message)
    {
        if (websocket.State == WebSocketState.Open)
        {
            await websocket.SendText(message);
        }
    }

    private async void OnApplicationQuit()
    {
        await websocket.Close();
    }
}
