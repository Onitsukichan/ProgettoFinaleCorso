using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasePlayer : BaseCard
{
    [SerializeField]
    public string characterName;
    [SerializeField]
    public string title;
    [SerializeField]
    public int maxStamina;
    [SerializeField]
    public int maxSanity;

    [SerializeField]
    public List<ItemType> startingItems;

}
