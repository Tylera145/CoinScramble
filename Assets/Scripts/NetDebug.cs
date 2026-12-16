using Unity.Netcode;
using UnityEngine;

public class NetDebug : MonoBehaviour
{
    void Start()
    {
        var nm = NetworkManager.Singleton;
        nm.OnClientConnectedCallback += id => Debug.Log($"[NetDebug] Client connected: {id} (I am host: {nm.IsHost}, server: {nm.IsServer})");
        nm.OnClientDisconnectCallback += id =>
        {
            Debug.Log($"[NetDebug] Client disconnected: {id}. Reason: '{nm.DisconnectReason}'");
        };
        nm.OnTransportFailure += () => Debug.LogError("[NetDebug] Transport failure");
    }
}