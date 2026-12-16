using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class Coin : NetworkBehaviour
{
    public static readonly List<Coin> All = new();

    public override void OnNetworkSpawn() => All.Add(this);
    public override void OnNetworkDespawn() => All.Remove(this);

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsServer || !IsSpawned) return;   
        if (other.TryGetComponent(out Player p))
        {
            p.Score.Value++;
            NetworkObject.Despawn();           
        }
    }
}