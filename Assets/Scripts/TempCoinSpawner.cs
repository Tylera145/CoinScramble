using Unity.Netcode;
using UnityEngine;

public class TempCoinSpawner : MonoBehaviour
{
    [SerializeField] NetworkObject coinPrefab;
    [SerializeField] int maxCoins = 25;
    [SerializeField] Vector2 arena = new(16, 9);
    float timer;

    void Update()
    {
        var nm = NetworkManager.Singleton;
        if (nm == null || !nm.IsServer) return;   

        timer -= Time.deltaTime;
        if (timer <= 0f && Coin.All.Count < maxCoins)
        {
            var pos = new Vector3(Random.Range(-arena.x / 2, arena.x / 2),
                                  Random.Range(-arena.y / 2, arena.y / 2), 0);
            Instantiate(coinPrefab, pos, Quaternion.identity).Spawn();
            timer = 0.3f;
        }
    }
}