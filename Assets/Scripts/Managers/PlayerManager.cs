using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance { get; private set; }

    public BasePlayer activePlayer { get; private set; }

    [Header("Statistiche (temporanee finché non c'è CharacterCardSO)")]
    [SerializeField] private int maxStamina = 5;
    [SerializeField] private int maxSanity = 5;

    public int Stamina { get; private set; }
    public int Sanity { get; private set; }
    public int ClueTokens { get; private set; }

    public int MaxStamina => maxStamina;
    public int MaxSanity => maxSanity;

    private readonly List<BaseItem> inventory = new List<BaseItem>();
    public IReadOnlyList<BaseItem> Inventory => inventory;

    // Eventi per la UI e per gli altri manager
    public event Action<int, int> OnStaminaChanged;   // (valore, massimo)
    public event Action<int, int> OnSanityChanged;
    public event Action<TrophyInventory> OnTrophiesChanged;
    public event Action<int> OnClueTokensChanged;
    public event Action<BaseItem> OnItemGained;
    public event Action<BaseItem> OnItemLost;
    public event Action OnPlayerDevoured;
    public TrophyInventory TrophyInventory { get; private set; } = new TrophyInventory();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        Stamina = maxStamina;
        Sanity = maxSanity;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // ---------- Inizializzazione ----------

    public void InitializeFromCharacter(BasePlayer character)
    {
        if (character == null) return;
        activePlayer = character;
        maxStamina = character.maxStamina;
        maxSanity = character.maxSanity;
        Stamina = maxStamina;
        Sanity = maxSanity;

        inventory.Clear();
        ClueTokens = 0;
        TrophyInventory.Clear();

        if (character.startingItems != null)
        {
            foreach (var item in character.startingItems)
            { //TODO: se l'item non è nullo, allora in base al tipo pesca una carta oggetto
              }
                
        }

        RaiseAll();
    }

    // ---------- Stamina / Sanità ----------

    public void ChangeStamina(int delta)
    {
        if (delta == 0) return;
        int before = Stamina;
        Stamina = Mathf.Clamp(Stamina + delta, 0, maxStamina);
        if (Stamina != before) OnStaminaChanged?.Invoke(Stamina, maxStamina);
        CheckDevoured();
    }

    public void ChangeSanity(int delta)
    {
        if (delta == 0) return;
        int before = Sanity;
        Sanity = Mathf.Clamp(Sanity + delta, 0, maxSanity);
        if (Sanity != before) OnSanityChanged?.Invoke(Sanity, maxSanity);
        CheckDevoured();
    }

    public void RestoreAllStamina() => ChangeStamina(maxStamina);
    public void RestoreAllSanity() => ChangeSanity(maxSanity);

    /// <summary>Verifica preventiva: l'attività sanità/stamina è tentabile?</summary>
    public bool CanPayHealthCost(int health, int stamina)
        => Sanity - health > 0 && Stamina - stamina > 0;

    private void CheckDevoured()
    {
        if (Stamina <= 0 || Sanity <= 0)
            OnPlayerDevoured?.Invoke();
    }


    // ---------- Indizi ----------

    public void AddClueToken(int amount = 1)
    {
        if (amount <= 0) return;
        ClueTokens += amount;
        OnClueTokensChanged?.Invoke(ClueTokens);
    }

    public bool TrySpendClueToken()
    {
        if (ClueTokens <= 0) return false;
        ClueTokens--;
        OnClueTokensChanged?.Invoke(ClueTokens);
        return true;
    }

    // ---------- Inventario ----------

    public void AddItem(BaseItem item)
    {
        if (item == null) return;
        inventory.Add(item);
        OnItemGained?.Invoke(item);
    }

    public bool RemoveItem(BaseItem item)
    {
        if (item == null) return false;
        if (!inventory.Remove(item)) return false;
        OnItemLost?.Invoke(item);
        return true;
    }

    public int CountItems(ItemType kind)
    {
        int count = 0;
        foreach (var item in inventory)
            if (item != null && item.itemKind == kind) count++;
        return count;
    }

    // ---------- Azioni dell'area d'entrata ----------

    /// <summary>Curarsi gratis: +1 stamina oppure +1 sanità.</summary>
    public void HealFree(bool stamina)
    {
        if (stamina) ChangeStamina(1);
        else ChangeSanity(1);
    }

    /// <summary>Curarsi spendendo 2 trofei: tutta la stamina o tutta la sanità.</summary>
    public bool HealFullWithTrophies(bool stamina)
    {
        if (!SpendTrophies(2)) return false;
        if (stamina) RestoreAllStamina();
        else RestoreAllSanity();
        return true;
    }

    /// <summary>Curarsi spendendo 4 trofei: tutta la stamina e tutta la sanità.</summary>
    public bool HealEverythingWithTrophies()
    {
        if (!SpendTrophies(4)) return false;
        RestoreAllStamina();
        RestoreAllSanity();
        return true;
    }

    private void RaiseAll()
    {
        OnStaminaChanged?.Invoke(Stamina, maxStamina);
        OnSanityChanged?.Invoke(Sanity, maxSanity);
        OnTrophiesChanged?.Invoke(TrophyInventory);
        OnClueTokensChanged?.Invoke(ClueTokens);
    }

    public bool CanPay(int cost) => TrophyInventory.TotalTrophies >= cost;

    public bool SpendTrophies(int cost)
    {
        if (cost <= 0) return true;
        if (!CanPay(cost)) return false;

        var taken = TrophyInventory.TakeForCost(cost);
        return CommitSpend(taken);
    }

    // da usare quando si aggiungerà la scelta del giocatore
    public bool SpendTrophies(IReadOnlyList<TrophyEntry> chosen, int cost)
    {
        if (chosen == null || chosen.Count == 0) return false;
        if (cost <= 0) return true;

        int covered = 0;
        foreach (var e in chosen)
        {
            if (e == null || !TrophyInventory.Entries.Contains(e)) return false;
            covered += e.card.nrOfThrophies;
        }
        if (covered < cost) return false; 

        return CommitSpend(new List<TrophyEntry>(chosen));
    }

    private bool CommitSpend(List<TrophyEntry> taken)
    {
        if (taken == null) return false;

        foreach (var entry in taken)
        {
            TrophyInventory.Remove(entry);
            DeckManager.Instance?.ReturnCard(entry);
        }

        OnTrophiesChanged?.Invoke(TrophyInventory);
        return true;
    }
}
