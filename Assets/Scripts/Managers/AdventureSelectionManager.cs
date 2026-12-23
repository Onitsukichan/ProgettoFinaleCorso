using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AdventureSelectionManager : MonoBehaviour
{
    public static AdventureSelectionManager Instance { get; private set; }

    public BaseTaskCard SelectedCard { get; private set; }
    public bool HasSelection => SelectedCard != null;

    /// <summary>True quando il giocatore è chiuso nella stanza e non può uscire.</summary>
    public bool IsLockedInRoom { get; private set; }

    public event Action<BaseTaskCard> OnSelectionChanged;
    public event Action<bool> OnLockChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void Select(BaseTaskCard card)
    {
        if (card == null) return;
        SelectedCard = card;
        OnSelectionChanged?.Invoke(SelectedCard);
    }

    public void Clear()
    {
        SelectedCard = null;
        OnSelectionChanged?.Invoke(null);
    }

    public void LockRoom()
    {
        IsLockedInRoom = true;
        OnLockChanged?.Invoke(true);
    }

    public void UnlockRoom()
    {
        IsLockedInRoom = false;
        OnLockChanged?.Invoke(false);
    }
}
