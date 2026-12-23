using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ProBuilder;

public class DieResult
{
    public DiceFace face;
    public DieState state;
    public DiceColor color;
    public bool IsJolly => DiceFaceMapper.IsJolly(face);
    public SingleTask? TaskSymbol => DiceFaceMapper.ToTaskSymbol(face);
}
public enum DieState { AVAILABLE, CONSUMED, HELD_BY_SPELL, FOCUSED , DISCARDED}
public enum DiceColor { GREEN, RED, YELLOW }