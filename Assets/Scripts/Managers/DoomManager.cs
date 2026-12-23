using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoomManager : MonoBehaviour
{
    public static DoomManager Instance { get; private set; }

    public BaseOlderOne GreatOldOne { get; private set; }
    public int DoomTrackIndex { get; private set; }
    public int ElderSignsCollected { get; private set; }
    public bool IsAwakened { get; private set; }
    public event System.Action<int> OnDoomChanged;        // nuovo indice
    public event System.Action<int> OnElderSignsChanged;  // totale segni
    public event System.Action OnAwakened;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void Initialize(BaseOlderOne greatOldOne)
    {
        GreatOldOne = greatOldOne;
        DoomTrackIndex = 0;
        ElderSignsCollected = 0;
        IsAwakened = false;
    }

    public void AdvanceDoom(int amount = 1)
    {
        if (GreatOldOne == null || IsAwakened) return;

        int target = Mathf.Clamp(DoomTrackIndex + amount, 0, GreatOldOne.doomTrack.Count);

        // il token copre la casella: il simbolo scatta quando la lascio
        for (int i = DoomTrackIndex; i < target; i++)
        {
            if (GreatOldOne.doomTrack[i] == DoomTrackSymbols.SPAWN_MONSTER)
                EventManager.Instance?.SpawnMonster();
        }

        DoomTrackIndex = target;
        OnDoomChanged?.Invoke(DoomTrackIndex);
        if (DoomTrackIndex >= GreatOldOne.doomTrack.Count)
        {
            IsAwakened = true;
            OnAwakened?.Invoke();
        }
    }

    public void AddElderSign(int amount = 1)
    {
        if (IsAwakened) return;
        ElderSignsCollected += amount;
        OnElderSignsChanged?.Invoke(ElderSignsCollected);
    }
}
