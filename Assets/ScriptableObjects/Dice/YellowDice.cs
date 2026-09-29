using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class YellowDice : BaseDice
{
    protected override string DiceColor => "yellow";

    public YellowDice()
    {
        faces = new List<DiceFace>
        {
            DiceFace.CLUE_4,
            DiceFace.CLUE_2,
            DiceFace.CLUE_3,
            DiceFace.PARCHMENT,
            DiceFace.CLUE_1,
            DiceFace.SKULL
        };
    }


}
