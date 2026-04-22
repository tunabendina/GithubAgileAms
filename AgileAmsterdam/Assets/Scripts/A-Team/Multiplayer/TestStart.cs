using System.Threading.Tasks;
using UnityEngine;
using FishNet;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using Unity.Networking.Transport.Relay;
using FishNet.Transporting;
using System;
using FishNet.Transporting.UTP;

public class TestStart : MonoBehaviour
{
    private async void Start()
    {
        try
        {
            await UnityServices.InitializeAsync();

            if (!AuthenticationService.Instance.IsSignedIn)
            {
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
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

            Allocation _allocation = await RelayService.Instance.CreateAllocationAsync(51);

            string _joinCode = await RelayService.Instance.GetJoinCodeAsync(_allocation.AllocationId);
            Debug.Log("HOST JOIN CODE: " + _joinCode);

            QuizUIController._instance.ShowJoinCode(_joinCode);

            RelayServerData relayServerData = new RelayServerData(_allocation, "dtls");
            
            SetRelayData(relayServerData);

            InstanceFinder.ServerManager.StartConnection();
            InstanceFinder.ClientManager.StartConnection();
        }
        catch (RelayServiceException e)
        {
            Debug.LogError("Failed to start Relay Host: " + e);
        }
    }

    public async void StartClient(string _joinCode)
    {
        try
        {
            JoinAllocation _joinAllocation = await RelayService.Instance.JoinAllocationAsync(_joinCode);

            RelayServerData _relayServerData = new RelayServerData(_joinAllocation, "dtls");
            SetRelayData(_relayServerData);

            InstanceFinder.ClientManager.StartConnection();
        }
        catch (RelayServiceException e)
        {
            Debug.LogError("Failed to join Relay Client (wrong code?): " + e);
        }
    }

    private void SetRelayData(RelayServerData _relayServerData)
    {
        Transport _transport = InstanceFinder.TransportManager.Transport;

        if (_transport is UnityTransport utp)
        {
            utp.SetRelayServerData(_relayServerData);
        }
        else
        {
            Debug.LogError("Active transport is not UnityTransport. Relay requires UnityTransport.");
        }
    }
}