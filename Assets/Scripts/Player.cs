using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class Player : NetworkBehaviour
{
    public static readonly List<Player> All = new();

    public NetworkVariable<int> Score = new(0);
    public NetworkVariable<int> TotalScore = new(0);
    public NetworkVariable<Color> PlayerColor = new(Color.white);

    [SerializeField] float speed = 6f;
    [SerializeField] Vector2 arena = new(16, 9);
    [SerializeField] TMPro.TMP_Text label;
    SpriteRenderer sr;

    void Awake() => sr = GetComponent<SpriteRenderer>();

    public override void OnNetworkSpawn()
    {
        All.Add(this);

        if (IsServer)
            PlayerColor.Value = Color.HSVToRGB((OwnerClientId * 0.137f) % 1f, 0.75f, 1f);

        sr.color = PlayerColor.Value;
        label.text = IsOwner ? "YOU" : "P" + (OwnerClientId + 1);
        PlayerColor.OnValueChanged += OnColorChanged;

        if (IsOwner)
            transform.position = new Vector2(
                Random.Range(-arena.x / 2, arena.x / 2),
                Random.Range(-arena.y / 2, arena.y / 2));
    }

    public override void OnNetworkDespawn()
    {
        All.Remove(this);
        PlayerColor.OnValueChanged -= OnColorChanged;
    }

    void OnColorChanged(Color _, Color c) => sr.color = c;

   void Update()
    {
        if (!IsOwner) return;
        if (GameManager.Instance == null ||
            GameManager.Instance.State.Value != GameState.Playing) return;

        Vector2 input = new(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        Vector3 pos = transform.position + (Vector3)(input.normalized * speed * Time.deltaTime);
        pos.x = Mathf.Clamp(pos.x, -arena.x / 2, arena.x / 2);
        pos.y = Mathf.Clamp(pos.y, -arena.y / 2, arena.y / 2);
        transform.position = pos;
    }
}
