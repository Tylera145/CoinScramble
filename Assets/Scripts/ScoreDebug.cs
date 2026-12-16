using Unity.Netcode;
using UnityEngine;

public class ScoreDebug : MonoBehaviour
{
    void OnGUI()
    {
        var gm = GameManager.Instance;
        var nm = NetworkManager.Singleton;
        if (gm == null || nm == null || !nm.IsListening) return;

        GUI.skin.label.fontSize = 22;
        GUI.skin.button.fontSize = 22;

        float y = 10;
        GUI.Label(new Rect(10, y, 500, 30), $"State: {gm.State.Value}   Time: {gm.SecondsLeft.Value}");
        y += 35;

        foreach (var p in Player.All)
        {
            GUI.Label(new Rect(10, y, 500, 30),
                $"Player {p.OwnerClientId + 1}: {p.Score.Value}  (total {p.TotalScore.Value})");
            y += 30;
        }

        if (nm.IsServer)
        {
            if (gm.State.Value == GameState.Lobby && GUI.Button(new Rect(10, y + 10, 220, 40), "Start Round"))
                gm.StartRound();
            if (gm.State.Value == GameState.Finished && GUI.Button(new Rect(10, y + 10, 220, 40), "Back to Lobby"))
                gm.BackToLobby();
        }
        else if (gm.State.Value == GameState.Lobby)
        {
            GUI.Label(new Rect(10, y + 10, 500, 30), "Waiting for host to start...");
        }
    }
}