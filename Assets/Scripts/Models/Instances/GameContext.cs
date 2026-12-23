using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class GameContext
{
    public BasePlayer activePlayer;          // il personaggio che sta giocando. in caso si faccia multiplayer è da gestire
    public List<DiceFace> lastResults;       // risultati dell'ultimo tiro
    public List<DiceFace> rerollableDice;    // dadi ancora disponibili
    public int currentDoomTrackIndex;
    public int currentElderSignsCollected;
    public BaseOlderOne greatOldOne;
    public bool greatOldOneAwakened;
    public HourOfClock actualClockHour;
}

public enum HourOfClock
{
    Midnight, Three, Six, Nine
}
