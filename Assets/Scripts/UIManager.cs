using System.Linq;
using System.Threading.Tasks;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    enum Panel { Menu, Lobby, Hud, Results }
    const int MaxPlayers = 15;

    [Header("Panels")]
    [SerializeField] GameObject menuPanel;
    [SerializeField] GameObject lobbyPanel;
    [SerializeField] GameObject hudPanel;
    [SerializeField] GameObject resultsPanel;

    [Header("Menu")]
    [SerializeField] TMP_InputField codeInput;
    [SerializeField] TMP_Text statusText;
    [SerializeField] Button hostButton;
    [SerializeField] Button joinButton;

    [Header("Lobby")]
    [SerializeField] TMP_Text lobbyCodeText;
    [SerializeField] TMP_Text lobbyCountText;
    [SerializeField] TMP_Text lobbyListText;
    [SerializeField] GameObject startButton;
    [SerializeField] GameObject lobbyWaitingText;

    [Header("HUD")]
    [SerializeField] TMP_Text timerText;
    [SerializeField] TMP_Text myScoreText;
    [SerializeField] TMP_Text leaderboardText;

    [Header("Results")]
    [SerializeField] TMP_Text resultsTitleText;
    [SerializeField] TMP_Text resultsListText;
    [SerializeField] TMP_Text statsText;
    [SerializeField] GameObject playAgainButton;
    [SerializeField] GameObject resultsWaitingText;

    string joinCode = "";
    string disconnectMessage;
    Panel? shown;
    float refreshTimer;

    void Start()
    {
        Show(Panel.Menu);
        NetworkManager.Singleton.OnClientDisconnectCallback += OnDisconnected;
    }

    void OnDestroy()
    {
        if (NetworkManager.Singleton != null)
            NetworkManager.Singleton.OnClientDisconnectCallback -= OnDisconnected;
    }

    void OnApplicationQuit()
    {
        var nm = NetworkManager.Singleton;
        if (nm != null && nm.IsListening) nm.Shutdown();  
    }

    void OnDisconnected(ulong clientId)
    {
        var nm = NetworkManager.Singleton;
        if (nm.IsServer) return;   
        disconnectMessage = string.IsNullOrEmpty(nm.DisconnectReason)
            ? "The host left the game." : nm.DisconnectReason;
    }

    void Update()
    {
        Panel target = DecidePanel();
        if (shown != target) Show(target);

        refreshTimer -= Time.unscaledDeltaTime;
        if (refreshTimer <= 0f)
        {
            refreshTimer = 0.25f;
            Refresh();
        }
    }

    Panel DecidePanel()
    {
        var nm = NetworkManager.Singleton;
        var gm = GameManager.Instance;
        bool inGame = nm != null && nm.IsListening && (nm.IsServer || nm.IsConnectedClient);
        if (!inGame || gm == null) return Panel.Menu;

        return gm.State.Value switch
        {
            GameState.Playing => Panel.Hud,
            GameState.Finished => Panel.Results,
            _ => Panel.Lobby
        };
    }

    void Show(Panel p)
    {
        bool cameFromGame = shown.HasValue && shown.Value != Panel.Menu;
        shown = p;

        menuPanel.SetActive(p == Panel.Menu);
        lobbyPanel.SetActive(p == Panel.Lobby);
        hudPanel.SetActive(p == Panel.Hud);
        resultsPanel.SetActive(p == Panel.Results);

        bool host = NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer;
        startButton.SetActive(host);
        lobbyWaitingText.SetActive(!host);
        playAgainButton.SetActive(host);
        resultsWaitingText.SetActive(!host);

        if (p == Panel.Menu)
        {
            SetBusy(false);
            SetStatus(cameFromGame ? (disconnectMessage ?? "You left the game.") : "");
            disconnectMessage = null;
        }
        if (p == Panel.Results) RecordResult();

        Refresh();
    }

    void Refresh()
    {
        var gm = GameManager.Instance;
        if (gm == null || shown == null) return;
        var players = Player.All.ToList();   

        if (shown == Panel.Lobby)
        {
            lobbyCodeText.text = $"Join code:  <b>{joinCode}</b>";
            lobbyCountText.text = $"{players.Count} / {MaxPlayers} players";
            lobbyListText.text = string.Join("\n",
                players.OrderBy(p => p.OwnerClientId).Select(Describe));
        }
        else if (shown == Panel.Hud)
        {
            timerText.text = gm.SecondsLeft.Value.ToString();
            var me = players.FirstOrDefault(p => p.IsOwner);
            myScoreText.text = me != null ? $"Your coins: {me.Score.Value}" : "";
            leaderboardText.text = "<b>Top 5</b>\n" + string.Join("\n",
                players.OrderByDescending(p => p.Score.Value)
                       .ThenBy(p => p.OwnerClientId)
                       .Take(5)
                       .Select((p, i) => $"{i + 1}. {Describe(p)}  {p.Score.Value}"));
        }
        else if (shown == Panel.Results)
        {
            var ranked = players.OrderByDescending(p => p.Score.Value)
                                .ThenBy(p => p.OwnerClientId).ToList();
            if (ranked.Count == 0) resultsTitleText.text = "Round over!";
            else
            {
                bool tie = ranked.Count > 1 && ranked[1].Score.Value == ranked[0].Score.Value;
                resultsTitleText.text = tie
                    ? "It's a tie!"
                    : $"{Name(ranked[0])} wins with {ranked[0].Score.Value} coins!";
            }
            resultsListText.text = string.Join("\n", ranked.Select((p, i) =>
                $"{i + 1}. {Describe(p)}   round {p.Score.Value}   total {p.TotalScore.Value}"));
        }
    }

    static string Name(Player p) => $"Player {p.OwnerClientId + 1}";

    static string Describe(Player p) =>
        $"<color=#{ColorUtility.ToHtmlStringRGB(p.PlayerColor.Value)}>{Name(p)}</color>{(p.IsOwner ? " (you)" : "")}";

    void RecordResult()
    {
        var players = Player.All.ToList();
        var me = players.FirstOrDefault(p => p.IsOwner);
        if (me == null) return;

        int score = me.Score.Value;
        int top = players.Max(p => p.Score.Value);

        int best = PlayerPrefs.GetInt("BestRound", 0);
        bool newBest = score > best;
        if (newBest) { best = score; PlayerPrefs.SetInt("BestRound", best); }

        int lifetime = PlayerPrefs.GetInt("LifetimeCoins", 0) + score;
        PlayerPrefs.SetInt("LifetimeCoins", lifetime);

        int wins = PlayerPrefs.GetInt("Wins", 0);
        if (score > 0 && score == top) { wins++; PlayerPrefs.SetInt("Wins", wins); }

        PlayerPrefs.Save();

        statsText.text = (newBest ? "<b>New personal best!</b>   " : "") +
            $"Best round: {best}   Wins: {wins}   Lifetime coins: {lifetime}";
    }

    public async void OnHostClicked()
    {
        SetBusy(true);
        disconnectMessage = null;
        await ResetNetwork();
        SetStatus("Creating game...");

        string code = await RelayManager.Instance.StartHost();
        if (code == null)
        {
            await ResetNetwork();
            SetStatus("Could not create a game. Check your internet connection.");
            SetBusy(false);
            return;
        }
        joinCode = code;
    }

    public async void OnJoinClicked()
    {
        string code = codeInput.text.Trim().ToUpper();
        if (code.Length < 4) { SetStatus("Type the join code first."); return; }

        SetBusy(true);
        disconnectMessage = null;
        await ResetNetwork();
        SetStatus("Joining...");

        bool started = await RelayManager.Instance.StartClient(code);
        if (!started)
        {
            await ResetNetwork();
            SetStatus("Could not join. Check the code and try again.");
            SetBusy(false);
            return;
        }

        var nm = NetworkManager.Singleton;
        float waited = 0f;
        while (!nm.IsConnectedClient && waited < 10f)
        {
            await Task.Delay(100);
            waited += 0.1f;
        }

        if (!nm.IsConnectedClient)
        {
            await ResetNetwork();
            SetStatus("Connection timed out. Is the host still running?");
            SetBusy(false);
            return;
        }
        joinCode = code;
    }

    public void OnStartClicked()     => GameManager.Instance?.StartRound();
    public void OnPlayAgainClicked() => GameManager.Instance?.BackToLobby();

    async Task ResetNetwork()
    {
        var nm = NetworkManager.Singleton;
        if (nm.IsListening) nm.Shutdown();
        while (nm.ShutdownInProgress) await Task.Delay(100);
    }

    void SetStatus(string msg) => statusText.text = msg;

    void SetBusy(bool busy)
    {
        hostButton.interactable = !busy;
        joinButton.interactable = !busy;
        codeInput.interactable = !busy;
    }
}