using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }


    [Header("Setup partita")]
    [SerializeField] private BasePlayer startingCharacter;
    [SerializeField] private BaseOlderOne startingAncientOne;

    [Header("Avvio")]
    [SerializeField] private bool autoStart = true;

    public bool IsGameStarted { get; private set; }
    [Header("Eventi")]
    [SerializeField] private EventHub hub;

    public EventHub Hub => hub;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (hub == null) Debug.LogError("[GameManager] EventHub mancante.");
        else GameEvents.SetHub(hub);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Start()
    {
        if (autoStart) StartGame();
    }

    public void StartGame()
    {
        if (IsGameStarted) return;

        if (PlayerManager.Instance == null || DeckManager.Instance == null ||
            DoomManager.Instance == null || TurnManager.Instance == null ||
            MonsterRegistry.Instance == null || EffectResolver.Instance == null)
        {
            Debug.LogError("[GameManager] Manca un manager nella scena.");
            return;
        }

        if (startingCharacter == null || startingAncientOne == null)
        {
            Debug.LogError("[GameManager] startingCharacter o startingAncientOne mancante.");
            return;
        }

        PlayerManager.Instance.InitializeFromCharacter(startingCharacter);

        DoomManager.Instance.Initialize(startingAncientOne);

        DeckManager.Instance.activeAncientOne = startingAncientOne;
        DeckManager.Instance.ResetDecks();
        DeckManager.Instance.SetupAdventureRow();

        MonsterRegistry.Instance.ResetDeck();

        TurnManager.Instance.StartGame();

        IsGameStarted = true;
        Debug.Log("[GameManager] Partita avviata.");
    }

    public void RestartGame()
    {
        IsGameStarted = false;
        StartGame();
    }

}
