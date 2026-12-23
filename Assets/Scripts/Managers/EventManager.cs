using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    public static EventManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // ---------- Costruzione del contesto ----------

    public GameContext BuildContext()
    {
        var pool = DicePoolManager.Instance;
        var doom = DoomManager.Instance;
        var turn = TurnManager.Instance;
        var pm = PlayerManager.Instance;

        return new GameContext
        {
            activePlayer = pm.activePlayer,
            greatOldOne = doom != null ? doom.GreatOldOne : null,
            lastResults = pool != null ? new List<DiceFace>(pool.LastResults) : new List<DiceFace>(),
            currentDoomTrackIndex = doom != null ? doom.DoomTrackIndex : 0,
            currentElderSignsCollected = doom != null ? doom.ElderSignsCollected : 0,
            greatOldOneAwakened = doom != null && doom.IsAwakened,
            actualClockHour = turn != null ? turn.CurrentHour : HourOfClock.Midnight
        };
    }

    // ---------- Esecuzione per trigger ----------

    public void FireEffects(IEnumerable<BaseEffect> effects, EffectTrigger trigger, GameContext context)
    {
        if (effects == null) return;

        foreach (var effect in effects)
        {
            if (effect == null) continue;
            if ((effect.trigger & trigger) == 0) continue;

            ExecuteEffect(effect, context);
        }
    }

    public void FireSingleEffect(BaseEffect effect, EffectTrigger trigger, GameContext context)
    {
        if (effect == null) return;
        if ((effect.trigger & trigger) == 0) return;

        ExecuteEffect(effect, context);
    }

    public void ExecuteEffect(BaseEffect effect, GameContext context)
    {
        // Se l'effetto ha una condizione, valuta prima se va applicato o va applicata l'alternativa
        if (effect.requirementOnChoice.type != RequirementType.None)
        {
            if (CheckRequirement(effect.requirementOnChoice, context))
            {
                effect.ApplyEffect(context);
            }
            else if (effect.requirementOnChoice.alternativeEffect != null)
            {
                effect.requirementOnChoice.alternativeEffect.ApplyEffect(context);
            }
            else
            {
                Debug.LogWarning($"Requisito {effect.requirementOnChoice.type} non soddisfatto su {effect.name}, nessuna alternativa");
            }
            return;
        } 

            effect.ApplyEffect(context);
    }

    // ---------- Valutazione dei requisiti ----------

    public bool CheckRequirement(EffectRequirement req, GameContext context)
    {
        var pm = PlayerManager.Instance;
        if (pm == null) return false;

        switch (req.type)
        {
            case RequirementType.AtLeastNrOfItems:
                return pm.CountItems(req.requiredItemType) >= req.requiredAmount;

            case RequirementType.MonsterLessThen:
                return MonsterRegistry.Instance != null &&
                       MonsterRegistry.Instance.MonstersInPlay < req.requiredAmount;

            case RequirementType.AtLeastSanityPoints:
                return pm.Sanity >= req.requiredAmount;

            case RequirementType.AtLeastStaminaPoints:
                return pm.Stamina >= req.requiredAmount;

            case RequirementType.AtLeastNrClues:
                return pm.ClueTokens >= req.requiredAmount;

            case RequirementType.LosingSanity:
                return pm.Sanity - req.requiredAmount > 0;

            case RequirementType.LosingStamina:
                return pm.Stamina - req.requiredAmount > 0;

            case RequirementType.DiscardItems:
                return pm.CountItems(req.requiredItemType) >= req.requiredAmount;

            default:
                return true;
        }


    }
    public void SpawnMonster()
    {
        var registry = MonsterRegistry.Instance;
        var decks = DeckManager.Instance;
        if (registry == null || decks == null) return;

        var monster = registry.DrawRandom();
        if (monster == null) return;

        var cards = new List<BaseTaskCard>();
        foreach (var slot in decks.AdventureCardsInPlay) cards.Add(slot.card);
        foreach (var card in decks.OtherworldCardsInPlay) cards.Add(card);

        var target = registry.ChooseCardForMonster(cards);
        if (target == null) return;

        registry.PlaceOn(target, monster, 0);

    }

    public void FireMidnightEffects()
    {
        var decks = DeckManager.Instance;
        if (decks == null) return;
        var context = BuildContext();

        // 1. tutte le carte avventura in gioco
        foreach (var slot in decks.AdventureCardsInPlay)
            FireSingleEffect(slot.card.midnightEffect, EffectTrigger.Midnight, context);
        foreach (var card in decks.OtherworldCardsInPlay)
            FireSingleEffect(card.midnightEffect, EffectTrigger.Midnight, context);
        // 2. lingering della Mythos in corso, se è "la prossima mezzanotte"
        var mythos = decks.CurrentMythos;
        if (mythos != null)
            FireSingleEffect(mythos.persistentEffect, EffectTrigger.Midnight, context);

        // 3. drawEffects della Mythos successiva: si applicano subito, senza filtro trigger
        var next = decks.DrawMythos();
        var freshContext = BuildContext();
        if (next != null)
            foreach (var effect in next.drawEffects)
                ExecuteEffect(effect, freshContext);
    }
}

