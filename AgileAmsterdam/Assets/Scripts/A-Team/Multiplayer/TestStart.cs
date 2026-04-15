using FishNet;
using UnityEngine;
using UnityEngine.InputSystem;

public class TestStart : MonoBehaviour
{
    void Update()
    {
        if (Keyboard.current.hKey.wasPressedThisFrame)
        {
            Debug.Log("H pressed");

            if (InstanceFinder.NetworkManager == null)
            {
                Debug.LogError("No NetworkManager!");
                return;
            }

            InstanceFinder.ServerManager.StartConnection();
            InstanceFinder.ClientManager.StartConnection();
        }
    }
}