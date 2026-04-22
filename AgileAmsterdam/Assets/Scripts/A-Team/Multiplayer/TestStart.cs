using System.Threading.Tasks;
using UnityEngine;
using FishNet;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using Unity.Networking.Transport.Relay;
using FishNet.Transporting;
using System; // Needed for RelayServerData

public class TestStart : MonoBehaviour
{
    private async void Start()
    {
        try
        {
            // 1. Initialize Unity Services
            await UnityServices.InitializeAsync();

            // 2. Authenticate the player anonymously
            if (!AuthenticationService.Instance.IsSignedIn)
            {
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
                Debug.Log("Signed into Unity Cloud Automatically.");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error initializing Unity Services: " + e.Message);
        }
    }

    public async void StartHost()
    {
        try
        {
            Debug.Log("Starting Relay Setup...");
            // Request a Relay server that supports 4 players (Host + 3 Clients)
            Allocation allocation = await RelayService.Instance.CreateAllocationAsync(51);

            // Get the Join Code to share with friends
            string joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);
            Debug.Log("HOST JOIN CODE: " + joinCode);

            // Tell Quiz U.I. to show the code to the host!
            QuizUIController._instance.ShowJoinCode(joinCode);

            // Pass the cloud routing data into FishNet using reflection safely
            RelayServerData relayServerData = new RelayServerData(allocation, "dtls");
            
            // Note: Since new versions differ, setting Relay data relies on finding 
            // the active transport that implements the Relay configuration.
            SetRelayData(relayServerData);

            // Start the actual game!
            InstanceFinder.ServerManager.StartConnection();
            InstanceFinder.ClientManager.StartConnection();
        }
        catch (RelayServiceException e)
        {
            Debug.LogError("Failed to start Relay Host: " + e);
        }
    }

    public async void StartClient(string joinCode)
    {
        try
        {
            Debug.Log("Joining with code: " + joinCode);
            
            // Ask Unity cloud to connect us securely using the Join Code
            JoinAllocation joinAllocation = await RelayService.Instance.JoinAllocationAsync(joinCode);

            // Pass the cloud routing data into FishNet
            RelayServerData relayServerData = new RelayServerData(joinAllocation, "dtls");
            SetRelayData(relayServerData);

            // Start FishNet Client
            InstanceFinder.ClientManager.StartConnection();
        }
        catch (RelayServiceException e)
        {
            Debug.LogError("Failed to join Relay Client (wrong code?): " + e);
        }
    }

    // Helper method to pass the relay data dynamically into FishNet's active transport
    private void SetRelayData(RelayServerData relayServerData)
    {
        Transport transport = InstanceFinder.TransportManager.Transport;
        
        if (transport != null)
        {
            Type type = transport.GetType();
            
            // FIX: Explicitly tell Reflection to look for the method that takes exactly ONE parameter of type 'RelayServerData'
            System.Reflection.MethodInfo method = type.GetMethod("SetRelayServerData", new Type[] { typeof(RelayServerData) });
            
            if (method != null)
            {
                method.Invoke(transport, new object[] { relayServerData });
                Debug.Log("Relay data successfully injected into FishNet Transport.");
            }
            else
            {
                Debug.LogError($"The active transport '{transport.name}' does not support Unity Relay! You need a Unity Transport (UTP) mapped in FishNet.");
            }
        }
        else
        {
            Debug.LogError("No active transport found in FishNet.");
        }
    }
}