using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseOlderOne : BaseCard
{
    public BaseEffect attack;
    public BaseEffect specialAbility;
    public string attackDescription;
    public string ephitet;  // mostrato sotto displayName, font diverso
    public int elderSignsRequired;
    public List<DoomTrackSymbols> doomTrack;
    public List<BaseTask> tasks;

}
public enum DoomTrackSymbols
{
    NOTHING, SPAWN_MONSTER
}