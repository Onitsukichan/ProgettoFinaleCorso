using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static BaseEffect;

public class BaseEffect : ScriptableObject
{
    [SerializeField]
    public EffectKind kind = EffectKind.None;
    [SerializeField]
    public string descriptionOfTheEffect;
    [SerializeField]
    public int amount;
    [SerializeField]
    public EffectTrigger trigger;
    [SerializeField]
    public BaseItem item;

    public EffectRequirement requirementOnChoice;
    [Header("Scelta giocatore")]
    [SerializeField] 
    public string choicePrompt;
    [SerializeField]
    public List<EffectOption> options = new List<EffectOption>();

    public bool HasPlayerChoice => options != null && options.Count > 0;

    [SerializeField]
    public EffectChannelSO channel;
    public virtual void ApplyEffect(GameContext context)
    {
        if (channel == null)
        {
            Debug.LogWarning($"Effetto {name}: nessun EffectChannelSO collegato");
            return;
        }
        channel.Raise(new EffectPayload(this, context));
    }


    public enum EffectKind
    {
        None,
        LoseSanity,
        LoseStamina,
        GainSanity,
        GainStamina,
        GainClue,
        GainItem,
        LoseItem,
        AdvanceDoom,
        MonsterAppear
    }
    

}
[System.Flags]
public enum EffectTrigger { None = 0, Terror = 1, Midnight = 2, Optional = 4, Entry = 8 }

[System.Serializable]
public struct EffectRequirement
{
    public RequirementType type;
    public int requiredAmount;
    public ItemType requiredItemType;
    public BaseEffect alternativeEffect; //mappa gli effetti alternativi in caso si decida di soddisfare i requisiti dell'effetto che lo richiedono
}

public enum RequirementType
{
    None, AtLeastNrOfItems, MonsterLessThen, AtLeastSanityPoints, AtLeastStaminaPoints, AtLeastNrClues, LosingSanity, LosingStamina, DiscardItems
}


[Serializable]
public class EffectOption
{
    public string label;
    public BaseEffect effect;
}

public readonly struct EffectPayload
{
    public readonly BaseEffect source;   
    public readonly GameContext context;

    public EffectPayload(BaseEffect e, GameContext ctx)
    {
        source = e;
        context = ctx;
    }
}