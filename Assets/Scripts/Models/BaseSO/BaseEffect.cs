using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseEffect : ScriptableObject
{
    [SerializeField]
    public EffectTrigger trigger;
    [SerializeField]
    public string descriptionOfTheEffect;

    public EffectRequirement requirementOnChoice;
    public virtual void ApplyEffect(GameContext context )
    {
        Debug.Log("Basic effect, override the method");
    } 
}
[System.Flags]
public enum EffectTrigger { None = 0, Terror = 1, Midnight = 2, Optional = 4 }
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