using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Elder Sign/Dice/Red", fileName = "RedDice")]
public class RedDice : BaseDice
{
    protected override string DiceColor => "red";

    void OnEnable()
    {
        if (faces == null || faces.Count == 0)
        {
            faces = new List<DiceFace>
            {
                DiceFace.CLUE_4,
                DiceFace.CLUE_3,
                DiceFace.PARCHMENT,
                DiceFace.JOLLY,
                DiceFace.CLUE_2,
                DiceFace.SKULL
            };
        }
    }


}
