using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseTaskCard : ScriptableObject
{
    [SerializeField]
    protected BaseEffect cardOptionalEffect = null;
    [SerializeField]
    protected bool isTasksToDoInOrder = false;
    [SerializeField]
    protected List<RewardPenality> penalities;
    [SerializeField]
    protected List<RewardPenality> prizes;
    [SerializeField]
    protected int nrOfThrophies;
    [SerializeField]
    protected string cardName;
    [SerializeField]
    protected string cardDescription;
    
}
public enum RewardPenality
{
    COMMON_ITEM, UNIQUE_ITEM, SPELL, CLUE, ALLY, ELDER_SIGN, GATE, SANITY, STAMINA, MONSTER, DOOM
}