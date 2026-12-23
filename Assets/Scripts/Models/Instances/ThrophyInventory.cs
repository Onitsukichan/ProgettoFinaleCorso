using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrophyInventory
{
    private readonly List<TrophyEntry> entries = new List<TrophyEntry>();

    public IReadOnlyList<TrophyEntry> Entries => entries;
    public int TotalTrophies
    {
        get
        {
            int sum = 0;
            foreach (var entry in entries) sum += entry.card.nrOfThrophies;
            return sum;
        }
    }

    public void Add(TrophyEntry trophy)
    {
        if (trophy != null) entries.Add(trophy);
    }

    public void Clear()
    {
        entries.Clear();
    }

    public List<TrophyEntry> TakeForCost(int cost)
    {
        if (cost <= 0) return new List<TrophyEntry>();

        // 1. carta singola esatta
        var exact = entries.Find(e => e.card.nrOfThrophies == cost);
        if (exact != null) return new List<TrophyEntry> { exact };

        // 2. altrimenti accumula dal più piccolo 
        var sorted = new List<TrophyEntry>(entries);
        sorted.Sort((a, b) => a.card.nrOfThrophies.CompareTo(b.card.nrOfThrophies));

        var taken = new List<TrophyEntry>();
        int covered = 0;

        foreach (var e in sorted)
        {
            if (covered >= cost) break;
            taken.Add(e);
            covered += e.card.nrOfThrophies;
        }

        return covered >= cost ? taken : null;
    }

    public void Remove(TrophyEntry entry) => entries.Remove(entry);
}

public enum DeckOrigin { Adventure, Otherworld, Monster }

public class TrophyEntry
{
    public BaseTaskCard card;
    public DeckOrigin origin;
}
