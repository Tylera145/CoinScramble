using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport.Relay;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;

public class RelayManager : MonoBehaviour
{
    public static RelayManager Instance;
    void Awake() => Instance = this;

    async Task EnsureSignedIn()
    {
        if (UnityServices.State != ServicesInitializationState.Initialized)
            await UnityServices.InitializeAsync();
        if (!AuthenticationService.Instance.IsSignedIn)
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
    }

    public async Task<string> StartHost(int maxPlayers = 15)
    {
        try
        {
            await EnsureSignedIn();
            Allocation alloc = await RelayService.Instance.CreateAllocationAsync(maxPlayers - 1);
            string code = await RelayService.Instance.GetJoinCodeAsync(alloc.AllocationId);

            var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
            transport.SetRelayServerData(new RelayServerData(alloc, "dtls"));
            NetworkManager.Singleton.StartHost();
            return code;
        }
        catch (System.Exception e) { Debug.LogError(e); return null; }
    }

    public async Task<bool> StartClient(string joinCode)
    {
        try
        {
            await EnsureSignedIn();
            JoinAllocation join = await RelayService.Instance.JoinAllocationAsync(joinCode.Trim().ToUpper());

            var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
            transport.SetRelayServerData(new RelayServerData(join, "dtls"));
            return NetworkManager.Singleton.StartClient();
        }
        catch (System.Exception e) { Debug.LogError(e); return false; }
    }
}