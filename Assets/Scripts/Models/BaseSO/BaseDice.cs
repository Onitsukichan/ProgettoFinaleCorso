using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public abstract class BaseDice  : ScriptableObject
{
    protected List<DiceFace> faces;

    protected abstract string DiceColor {  get; }

    public List<DiceFace> Faces { get { return faces; } }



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


[System.Serializable]
public class DiceGroup
{
    public string label;              // "Green", "Red", "Yellow"
    public GameObject prefab;
    public int total = 0;             // quanti dadi di quel colore esistono
    public int lockedByCard = 0;      // quanti imprigionati da Mythos/avventura
    public bool inPool = false;       // il colore è stato aggiunto al pool da un'abilità/carta

    public int AvailableCount => inPool ? Mathf.Max(0, total - lockedByCard) : 0;
}