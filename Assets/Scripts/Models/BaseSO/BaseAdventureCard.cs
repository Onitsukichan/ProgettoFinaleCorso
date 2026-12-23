using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseAdventureCard : BaseTaskCard
{

    [SerializeField]
    public List<RewardPenality> penalities;
    [SerializeField]
    public List<RewardPenality> prizes;
    [SerializeField]
    public bool isTasksToDoInOrder = false;

    [SerializeField]
    public BaseEffect terrorEffect;
    [SerializeField]
    public BaseEffect midnightEffect;
    [SerializeField]
    public bool otherworldCard;
    void OnValidate()
    {
        Debug.Log($"[Card] {name} tasksRows={(tasksRows == null ? "NULL" : tasksRows.Count.ToString())}");
    }
}

public enum RewardPenality
{
    COMMON_ITEM, UNIQUE_ITEM, SPELL, CLUE, ALLY, ELDER_SIGN, GATE, SANITY, STAMINA, MONSTER, DOOM
}