using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseEffect : ScriptableObject
{
    [SerializeField]
    protected bool isMidnightEffect = false;
    [SerializeField]
    protected bool isTerrorEffect = false;
    [SerializeField]
    protected string descriptionOfTheEffect;
    [SerializeField]
    protected List<BaseEffect> choiceEffect = null;
    public void ApplyEffect()
    {
        Debug.Log("Basic effect, override the method");
    } 
}
