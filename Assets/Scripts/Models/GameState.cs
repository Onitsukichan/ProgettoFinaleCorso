using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GameState
{
    public string characterCardId;
    public int stamina, maxStamina;
    public int sanity, maxSanity;
    public int trophies;
    public int clueTokens;
    public List<string> inventoryItemIds;
    public List<int> inventoryTokens;
    public int doomTrackIndex;
    public int elderSignsCollected;
    public string greatOldOneCardId;
    public bool greatOldOneAwakened;
    public int clockHour;
    public string currentMythosCardId;
}
