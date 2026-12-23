using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeckManager : MonoBehaviour
{
    public static DeckManager Instance { get; private set; }

    [Header("Cataloghi (solo setup)")]
    [SerializeField] private List<BasePlayer> allCharacters;
    [SerializeField] private List<BaseOlderOne> allAncientOnes;

    public BaseOlderOne activeAncientOne;
    [Header("Mazzi avventura (setup)")]
    [SerializeField] private List<BaseAdventureCard> allAdventureCards;


    [Header("Mazzi avventura")]

    private readonly List<BaseAdventureCard> adventureDrawPile = new List<BaseAdventureCard>();
    private readonly List<BaseAdventureCard> adventureDiscard = new List<BaseAdventureCard>();
    private readonly List<BaseAdventureCard> otherworldDrawPile = new List<BaseAdventureCard>();
    private readonly List<BaseAdventureCard> otherworldDiscard = new List<BaseAdventureCard>();



    [Header("Mazzi oggetti (uno per tipo)")]
    [SerializeField] private List<BaseItem> commonItems;
    [SerializeField] private List<BaseItem> uniqueItems;
    [SerializeField] private List<BaseItem> spells;
    [SerializeField] private List<BaseItem> allies;

    [Header("Mazzo Mythos")]
    [SerializeField] private List<MythosCard> mythosDeck;

    // --- stato runtime ---
    public const int BaseAdventureSlots = 6;

    public List<AdventureSlot> AdventureCardsInPlay { get; } = new List<AdventureSlot>();
    public List<BaseAdventureCard> OtherworldCardsInPlay { get; } = new List<BaseAdventureCard>();
    public MythosCard CurrentMythos { get; private set; }

    private readonly Dictionary<ItemType, List<BaseItem>> itemPiles = new Dictionary<ItemType, List<BaseItem>>();
    private readonly List<MythosCard> mythosDrawPile = new List<MythosCard>();
    private readonly List<MythosCard> mythosDiscard = new List<MythosCard>();

    public IReadOnlyList<BasePlayer> AllCharacters => allCharacters;
    public IReadOnlyList<BaseOlderOne> AllAncientOnes => allAncientOnes;
    public event System.Action<bool> OnOtherworldPresenceChanged;   // true = almeno una carta in gioco

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        ResetDecks();
        SetupAdventureRow();
    }

    public void ResetDecks()
    {
        mythosDrawPile.Clear();
        mythosDrawPile.AddRange(mythosDeck);
        mythosDiscard.Clear();
        AdventureCardsInPlay.Clear();
        otherworldDiscard.Clear();
        adventureDiscard.Clear();
        adventureDrawPile.Clear();
        otherworldDrawPile.Clear();
        OtherworldCardsInPlay.Clear();
        CurrentMythos = null;
        NotifyOtherworld();
        itemPiles[ItemType.COMMON] = new List<BaseItem>(commonItems);
        itemPiles[ItemType.UNIQUE] = new List<BaseItem>(uniqueItems);
        itemPiles[ItemType.SPELL] = new List<BaseItem>(spells);
        itemPiles[ItemType.ALLY] = new List<BaseItem>(allies);
        foreach (var card in allAdventureCards)
        {
            if (card == null) continue;
            if (card.otherworldCard) otherworldDrawPile.Add(card);
            else adventureDrawPile.Add(card);
        }

        Debug.Log($"[Deck] adventure={adventureDrawPile.Count} otherworld={otherworldDrawPile.Count}");
    }

    // --- oggetti ---

    public BaseItem DrawItem(ItemType type)
    {
        if (!itemPiles.TryGetValue(type, out var pile) || pile.Count == 0) return null;

        var item = pile[0];
        pile.RemoveAt(0);
        return item;
    }

    public void ReturnItem(BaseItem item)
    {
        if (item == null) return;
        if (itemPiles.TryGetValue(item.itemKind, out var pile))
            pile.Add(item);
    }

    // --- mythos ---

    public MythosCard DrawMythos()
    {
        if (mythosDrawPile.Count == 0) ReshuffleMythos();
        if (mythosDrawPile.Count == 0) return null;

        var card = mythosDrawPile[0];
        mythosDrawPile.RemoveAt(0);

        if (CurrentMythos != null) mythosDiscard.Add(CurrentMythos);
        CurrentMythos = card;

        return card;
    }

    private void ReshuffleMythos()
    {
        mythosDrawPile.AddRange(mythosDiscard);
        mythosDiscard.Clear();

        for (int i = 0; i < mythosDrawPile.Count; i++)
        {
            int j = Random.Range(i, mythosDrawPile.Count);
            (mythosDrawPile[i], mythosDrawPile[j]) = (mythosDrawPile[j], mythosDrawPile[i]);
        }
    }


    public void SetupAdventureRow()
    {
        AdventureCardsInPlay.Clear();

        for (int i = 0; i < BaseAdventureSlots; i++)
        {
            var card = DrawFrom(adventureDrawPile, adventureDiscard);
            if (card == null) break;
            AdventureCardsInPlay.Add(new AdventureSlot { card = card, isBaseSlot = true });
        }
    }

    public BaseAdventureCard DrawFrom(List<BaseAdventureCard> drawPile, List<BaseAdventureCard> discard)
    {
        if (drawPile.Count == 0) Reshuffle(drawPile, discard);
        if (drawPile.Count == 0) return null;

        var card = drawPile[0];
        drawPile.RemoveAt(0);
        return card;
    }

    private void Reshuffle(List<BaseAdventureCard> drawPile, List<BaseAdventureCard> discard)
    {
        drawPile.AddRange(discard);
        discard.Clear();

        for (int i = 0; i < drawPile.Count; i++)
        {
            int j = Random.Range(i, drawPile.Count);
            (drawPile[i], drawPile[j]) = (drawPile[j], drawPile[i]);
        }
    }
    public void AddExtraAdventureCard()
    {
        var card = DrawFrom(adventureDrawPile, adventureDiscard);
        if (card == null) return;

        AdventureCardsInPlay.Add(new AdventureSlot { card = card, isBaseSlot = false });
    }

    public void ResolveAdventureCard(BaseAdventureCard card, TrophyInventory inventory)
    {
        var slot = AdventureCardsInPlay.Find(s => s.card == card);
        if (slot == null) return;

        AdventureCardsInPlay.Remove(slot);

        TrophyEntry entry = new TrophyEntry();
        entry.card = card;
        entry.origin = DeckOrigin.Adventure;
        inventory.Add(entry);

        if (slot.isBaseSlot)
        {
            var next = DrawFrom(adventureDrawPile, adventureDiscard);
            if (next != null)
                AdventureCardsInPlay.Add(new AdventureSlot { card = next, isBaseSlot = true });
        }
    }
    public void OpenGate()
    {
        var card = DrawFrom(otherworldDrawPile,otherworldDiscard);
        if (card == null) return;
        if(OtherworldCardsInPlay == null || OtherworldCardsInPlay.Count == 0)
        {
            NotifyOtherworld();
        }
        OtherworldCardsInPlay.Add(card);
       // MuseumSceneController.Instance?.ShowOtherworldCard(card);
    }

    public void ResolveOtherworldCard(BaseAdventureCard card, TrophyInventory inventory)
    {
        TrophyEntry entry = new TrophyEntry();
        entry.card = card;
        entry.origin = DeckOrigin.Otherworld;
        inventory.Add(entry);

        if (!OtherworldCardsInPlay.Remove(card)) return;

        // nessuna pesca di rimpiazzo
        if (OtherworldCardsInPlay.Count == 0)
            NotifyOtherworld();
    }
    public void ReturnCard(TrophyEntry entry)
    {
        switch (entry.origin)
        {
            case DeckOrigin.Adventure:
                if (entry.card is BaseAdventureCard adv) adventureDiscard.Add(adv);
                break;
            case DeckOrigin.Otherworld:
                if (entry.card is BaseAdventureCard oth) otherworldDiscard.Add(oth);
                break;
            case DeckOrigin.Monster:
                if (entry.card is BaseMonster mon) MonsterRegistry.Instance?.ReturnToDrawPile(mon);
                break;
        }
    }


    private void NotifyOtherworld()
    {
        OnOtherworldPresenceChanged?.Invoke(OtherworldCardsInPlay.Count > 0);
    }
}

public class AdventureSlot
{
    public BaseAdventureCard card;
    public bool isBaseSlot;    // true = una delle 6 di partenza
    public bool isResolved;
}