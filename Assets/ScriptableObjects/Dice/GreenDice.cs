using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
[CreateAssetMenu(menuName = "Elder Sign/Dice/Green", fileName = "GreenDice")]
public class GreenDice : BaseDice
{
    protected override string DiceColor => "green";

    void OnEnable()
    {
        if (faces == null || faces.Count == 0)
        {
            faces = new List<DiceFace>
            {
                DiceFace.CLUE_1,
                DiceFace.PARCHMENT,
                DiceFace.CLUE_3,
                DiceFace.TENTACLES,
                DiceFace.SKULL,
                DiceFace.CLUE_2
            };
        }
    }


}
