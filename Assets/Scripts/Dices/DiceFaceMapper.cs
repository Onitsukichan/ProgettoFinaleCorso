using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class DiceFaceMapper
{
    public static SingleTask? ToTaskSymbol(DiceFace face) => face switch
    {
        DiceFace.CLUE_1 or DiceFace.CLUE_2 or DiceFace.CLUE_3 or DiceFace.CLUE_4
            => SingleTask.INVESTIGATION,
        DiceFace.PARCHMENT => SingleTask.PARCHMENT,
        DiceFace.SKULL => SingleTask.SKULL,
        DiceFace.TENTACLES => SingleTask.TENTACLES,
        DiceFace.JOLLY => null,
        _ => null,
    };

    // quante investigazioni porta la faccia (0 per le facce non-CLUE)
    public static int ClueAmount(DiceFace face) => face switch
    {
        DiceFace.CLUE_1 => 1,
        DiceFace.CLUE_2 => 2,
        DiceFace.CLUE_3 => 3,
        DiceFace.CLUE_4 => 4,
        _ => 0,
    };

    public static bool IsJolly(DiceFace face) => face == DiceFace.JOLLY;
}