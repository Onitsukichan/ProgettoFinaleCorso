
using System;
using UnityEngine;

public abstract class GameEventSO : ScriptableObject { }


public abstract class GameEventSO<T> : GameEventSO
{
    private Action<T> handlers;

    public void Subscribe(Action<T> h) => handlers += h;
    public void Unsubscribe(Action<T> h) => handlers -= h;

    public void Raise(T payload) => handlers?.Invoke(payload);

    private void OnDisable() => handlers = null;
}