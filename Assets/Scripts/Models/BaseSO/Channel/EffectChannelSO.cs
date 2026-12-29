using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Elder Sign/Channels/Effect Channel")]
public class EffectChannelSO : ScriptableObject
{
    private Action<EffectPayload> handlers;

    public void Subscribe(Action<EffectPayload> h) => handlers += h;
    public void Unsubscribe(Action<EffectPayload> h) => handlers -= h;
    public void Raise(EffectPayload p) => handlers?.Invoke(p);
}