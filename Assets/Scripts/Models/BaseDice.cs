using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public abstract class BaseDice  : ScriptableObject
{
    protected List<DiceFace> faces;

    protected bool isLocked;
    protected abstract string DiceColor {  get; }

    public List<DiceFace> Faces { get { return faces; } }

    public void LockDice()
    {
        isLocked = true;
    }

    public void UnlockDice()
    {
        isLocked = false;
    }


    public DiceFace RollTheDie()
    {
        int faces = this.Faces.Count;
        DiceFace faceRolled =  Faces[Random.Range(0, faces)];
        Debug.Log("The " + DiceColor + " dice rolled: " + faceRolled);
        return faceRolled;
    }

}


public enum DiceFace
{
    CLUE_1, CLUE_2, CLUE_3, CLUE_4, PARCHMENT, SKULL, TENTACLES, JOLLY
}