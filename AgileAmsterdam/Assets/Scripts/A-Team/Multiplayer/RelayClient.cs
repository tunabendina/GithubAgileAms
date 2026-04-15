//using UnityEngine;
//using FishNet.Managing;
//using Unity.Services.Relay;
//using Unity.Services.Relay.Models;
//using Unity.Networking.Transport;
//using Unity.Networking.Transport.Relay;

//public class RelayClient : MonoBehaviour
//{
//    public async void Join(string joinCode)
//    {
//        JoinAllocation allocation = await RelayService.Instance.JoinAllocationAsync(joinCode);

//        var relayData = new RelayServerData(allocation, "dtls");

//        var transport = FindObjectOfType<UnityTransport>();
//        transport.SetRelayServerData(relayData);

//        NetworkManager.Instance.ClientManager.StartConnection();
//    }
//}