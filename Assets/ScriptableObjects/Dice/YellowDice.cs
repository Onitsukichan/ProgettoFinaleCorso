using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
[CreateAssetMenu(menuName = "Elder Sign/Dice/Yellow", fileName = "YellowDice")]
public class YellowDice : BaseDice
{
    protected override string DiceColor => "yellow";

    void OnEnable()
    {
        if (faces == null || faces.Count == 0)
        {
            faces = new List<DiceFace>
            {
                DiceFace.CLUE_4,
                DiceFace.CLUE_3,
                DiceFace.PARCHMENT,
                DiceFace.CLUE_1,
                DiceFace.CLUE_2,
                DiceFace.SKULL
            };
        }
    }


}
