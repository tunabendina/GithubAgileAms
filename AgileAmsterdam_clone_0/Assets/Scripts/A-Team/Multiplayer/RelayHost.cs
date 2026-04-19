using FishNet;
using FishNet.Managing;
// Add the specific FishyUnityTransport namespace. 
// Depending on the version you downloaded, it might be:
using FishNet.Transporting.UTP;
using System.Linq;
using Unity.Networking.Transport.Relay;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;

public class RelayHost : MonoBehaviour
{
    public async void StartHost()
    {
        try
        {
            await UnityServices.InitializeAsync();

            if (!AuthenticationService.Instance.IsSignedIn)
            {
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
            }

            Allocation allocation = await RelayService.Instance.CreateAllocationAsync(4);
            string joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);

            Debug.Log("JOIN CODE: " + joinCode);

            // Find the "dtls" endpoint manually instead of using the missing Netcode shortcut
            var dtlsEndpoint = allocation.ServerEndpoints.First(e => e.ConnectionType == "dtls");

            // Extract the connection details to create the RelayServerData explicitly
            var relayData = new RelayServerData(
                dtlsEndpoint.Host,
                (ushort)dtlsEndpoint.Port,
                allocation.AllocationIdBytes,
                allocation.ConnectionData,
                allocation.ConnectionData, // HostConnectionData is the same as ConnectionData for the host
                allocation.Key,
                dtlsEndpoint.Secure
            );

            // Look for FishNet's Unity Transport wrapper instead of the standard Unity NGO one
            var transport = FindFirstObjectByType<UnityTransport>();
            
            if (transport != null)
            {
                transport.SetRelayServerData(relayData);
            }
            else
            {
                Debug.LogError("Could not find FishyUnityTransport on the NetworkManager!");
                return;
            }

            InstanceFinder.ServerManager.StartConnection();
            InstanceFinder.ClientManager.StartConnection();
        }
        catch (RelayServiceException ex)
        {
            Debug.LogError($"Relay error: {ex.Message}");
        }
    }
}