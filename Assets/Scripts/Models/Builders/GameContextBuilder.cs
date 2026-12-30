using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GameContextBuilder
{
    public static GameContext Build()
    {
        var pm = PlayerManager.Instance;
        var dm = DoomManager.Instance;
        var dice = DicePoolManager.Instance;
        var clock = TurnManager.Instance;

        return new GameContext
        {
            activePlayer = pm != null ? pm.activePlayer : null,
            lastResults = dice != null ? dice.Results : new List<DieResult>(),
            currentDoomTrackIndex = dm != null ? dm.DoomTrackIndex : 0,
            currentElderSignsCollected = dm != null ? dm.ElderSignsCollected : 0,
            greatOldOne = dm != null ? dm.GreatOldOne : null,
            greatOldOneAwakened = dm != null && dm.IsAwakened,
            actualClockHour = clock != null ? clock.CurrentHour : default,
        };
    }
}
