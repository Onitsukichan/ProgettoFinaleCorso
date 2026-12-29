using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseItem : BaseCard
{
    public ItemType itemKind;
    public BaseEffect effect;
    public int nrTokenOnCardForDiscard;
}

public enum ItemType
{
    COMMON, UNIQUE, SPELL, ALLY, NONE
}