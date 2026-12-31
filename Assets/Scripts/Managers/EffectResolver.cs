using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectResolver : MonoBehaviour
{
    public static EffectResolver Instance { get; private set; }

    [SerializeField] private EffectChannelSO channel;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void OnEnable()
    {
        if (channel != null) channel.Subscribe(OnEffectRaised);
        else Debug.LogError("[EffectResolver] EffectChannelSO mancante.");
    }

    private void OnDisable()
    {
        if (channel != null) channel.Unsubscribe(OnEffectRaised);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // ---------- ingresso ----------

    private void OnEffectRaised(EffectPayload payload)
    {
        var effect = payload.source;
        if (effect == null) return;

        // requisito: se non soddisfatto, scatta l'alternativa
        if (effect.requirementOnChoice.type != RequirementType.None)
        {
            bool ok = EventManager.Instance != null &&
                      EventManager.Instance.CheckRequirement(effect.requirementOnChoice, payload.context);

            if (!ok)
            {
                var alt = effect.requirementOnChoice.alternativeEffect;
                if (alt != null) alt.ApplyEffect(payload.context);
                else Debug.LogWarning($"[EffectResolver] Requisito {effect.requirementOnChoice.type} non soddisfatto su {effect.name}, nessuna alternativa");
                return;
            }
        }

        if (effect.HasPlayerChoice)
        {
            ShowChoice(effect, payload.context);
            return;
        }

        Resolve(effect, payload.context);
    }

    // ---------- scelta giocatore ----------

    private void ShowChoice(BaseEffect effect, GameContext context)
    {
        var ui = ChoiceListUI.Instance;
        if (ui == null)
        {
            Debug.LogError("[EffectResolver] ChoiceListUI mancante in scena.");
            return;
        }

        var labels = new List<string>();
        foreach (var o in effect.options) labels.Add(o.label);

        ui.Open(labels, index =>
        {
            if (index < 0 || index >= effect.options.Count) return;
            var chosen = effect.options[index].effect;
            if (chosen == null) return;
            chosen.ApplyEffect(context);   // rientra nel canale, stesso percorso
        });
    }

    // ---------- risoluzione ad hoc ----------

    private void Resolve(BaseEffect effect, GameContext context)
    {
        var pm = PlayerManager.Instance;
        var dm = DoomManager.Instance;
        int amount = effect.amount;

        switch (effect.kind)
        {
            case BaseEffect.EffectKind.LoseSanity:
                if (pm != null) pm.ChangeSanity(-amount);
                break;

            case BaseEffect.EffectKind.LoseStamina:
                if (pm != null) pm.ChangeStamina(-amount);
                break;

            case BaseEffect.EffectKind.GainSanity:
                if (pm != null) pm.ChangeSanity(amount);
                break;

            case BaseEffect.EffectKind.GainStamina:
                if (pm != null) pm.ChangeStamina(amount);
                break;

            case BaseEffect.EffectKind.GainClue:
                if (pm != null) pm.AddClueToken(amount);
                break;

            case BaseEffect.EffectKind.GainItem:
                if (pm == null || effect.item == null) break;
                var item = DeckManager.Instance != null
                    ? DeckManager.Instance.DrawItem(effect.item.itemKind)
                    : null;
                if (item != null) pm.AddItem(item);
                else Debug.LogWarning($"[EffectResolver] nessun oggetto {effect.item.itemKind} nel mazzo");
                break;

            case BaseEffect.EffectKind.LoseItem:
                if (pm == null || effect.item == null) break;
                var owned = FindItem(pm, effect.item.itemKind);
                if (owned != null) pm.RemoveItem(owned);
                else Debug.LogWarning($"[EffectResolver] il giocatore non ha {effect.item.itemKind}");
                break;

            case BaseEffect.EffectKind.AdvanceDoom:
                if (dm != null) dm.AdvanceDoom(amount <= 0 ? 1 : amount);
                break;

            case BaseEffect.EffectKind.MonsterAppear:
                if (EventManager.Instance != null) EventManager.Instance.SpawnMonster();
                break;

            default:
                Debug.LogWarning($"[EffectResolver] EffectKind non gestito: {effect.kind} su {effect.name}");
                break;
        }
    }

    private static BaseItem FindItem(PlayerManager pm, ItemType kind)
    {
        foreach (var it in pm.Inventory)
            if (it != null && it.itemKind == kind) return it;
        return null;
    }
}