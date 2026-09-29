using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GreenDice : BaseDice
{
    protected override string DiceColor => "green";

    public GreenDice()
    {
        faces = new List<DiceFace>
        {
            DiceFace.CLUE_1,
            DiceFace.CLUE_2,
            DiceFace.CLUE_3,
            DiceFace.PARCHMENT,
            DiceFace.TENTACLES,
            DiceFace.SKULL
        };
    }


}
