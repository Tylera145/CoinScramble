using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public enum GameState { Lobby, Playing, Finished }

public class GameManager : NetworkBehaviour
{
    public static GameManager Instance;

    public NetworkVariable<GameState> State = new(GameState.Lobby);
    public NetworkVariable<int> SecondsLeft = new(0);   

    [SerializeField] NetworkObject coinPrefab;
    [SerializeField] float roundLength = 60f;
    [SerializeField] int maxCoins = 30;
    [SerializeField] Vector2 arena = new(16, 9);

    float timer;       
    float spawnTimer;

    void Awake() => Instance = this;

    void Update()
    {
        if (!IsServer || State.Value != GameState.Playing) return;

        timer -= Time.deltaTime;
        SecondsLeft.Value = Mathf.CeilToInt(Mathf.Max(timer, 0f));   

        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f && Coin.All.Count < maxCoins)
        {
            SpawnCoin();
            spawnTimer = 0.3f;
        }

        if (timer <= 0f) EndRound();
    }

    public void StartRound()
    {
        if (!IsServer || State.Value == GameState.Playing) return;
        foreach (var p in Player.All) p.Score.Value = 0;
        timer = roundLength;
        SecondsLeft.Value = Mathf.CeilToInt(roundLength);
        State.Value = GameState.Playing;
    }

    void EndRound()
    {
        State.Value = GameState.Finished;

        foreach (var coin in new List<Coin>(Coin.All))   
            coin.NetworkObject.Despawn();

        foreach (var p in Player.All)
            p.TotalScore.Value += p.Score.Value;          
    }

    public void BackToLobby()
    {
        if (IsServer && State.Value == GameState.Finished)
            State.Value = GameState.Lobby;
    }

    void SpawnCoin()
    {
        var pos = new Vector3(Random.Range(-arena.x / 2, arena.x / 2),
                              Random.Range(-arena.y / 2, arena.y / 2), 0);
        Instantiate(coinPrefab, pos, Quaternion.identity).Spawn();
    }
}