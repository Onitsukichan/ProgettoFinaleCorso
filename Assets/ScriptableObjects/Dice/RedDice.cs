using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RedDice : BaseDice
{
    protected override string DiceColor => "red";

    public RedDice()
    {
        faces = new List<DiceFace>
        {
            DiceFace.CLUE_4,
            DiceFace.CLUE_2,
            DiceFace.CLUE_3,
            DiceFace.PARCHMENT,
            DiceFace.JOLLY,
            DiceFace.SKULL
        };
    }


}
