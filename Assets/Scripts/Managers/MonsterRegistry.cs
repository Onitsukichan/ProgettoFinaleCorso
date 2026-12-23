using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterRegistry : MonoBehaviour
{
    public static MonsterRegistry Instance { get; private set; }

    [SerializeField] private List<BaseMonster> monsterDeck;
    private readonly List<BaseMonster> drawPile = new List<BaseMonster>();

    // carta → mostri piazzati su di essa
    private readonly Dictionary<BaseTaskCard, List<MonsterInstance>> monstersByCard
        = new Dictionary<BaseTaskCard, List<MonsterInstance>>();

    private readonly List<MonsterInstance> inPlay = new List<MonsterInstance>();
    public int MonstersInPlay => inPlay.Count;
    public IReadOnlyList<MonsterInstance> InPlay => inPlay;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        ResetDeck();
    }

    public void ResetDeck()
    {
        drawPile.Clear();
        drawPile.AddRange(monsterDeck);
        monstersByCard.Clear();
        inPlay.Clear();
    }

    public MonsterInstance DrawRandom()
    {
        if (drawPile.Count == 0) return null;

        int i = Random.Range(0, drawPile.Count);
        var data = drawPile[i];
        drawPile.RemoveAt(i);

        var instance = new MonsterInstance { data = data };
        inPlay.Add(instance);
        return instance;
    }

    public void PlaceOn(BaseTaskCard card, MonsterInstance monster, int rowIndex)
    {
        if (card == null || monster == null) return;

        monster.currentRowIndex = rowIndex;

        if (!monstersByCard.TryGetValue(card, out var list))
        {
            list = new List<MonsterInstance>();
            monstersByCard[card] = list;
        }
        list.Add(monster);
    }

    public IReadOnlyList<MonsterInstance> GetMonstersOn(BaseTaskCard card)
    {
        if (card != null && monstersByCard.TryGetValue(card, out var list))
            return list;
        return System.Array.Empty<MonsterInstance>();
    }

    public int CountOn(BaseTaskCard card)
    {
        return card != null && monstersByCard.TryGetValue(card, out var list) ? list.Count : 0;
    }

    public void MarkDefeated(BaseTaskCard card, MonsterInstance monster, TrophyInventory inventory)
    {
        if (monster == null) return;
        monster.isDefeated = true;
        inPlay.Remove(monster);

        if (card != null && monstersByCard.TryGetValue(card, out var list))
        {
            list.Remove(monster);
        }
        CollectMonster(monster, inventory);
    }

    public void CollectMonster(MonsterInstance monster, TrophyInventory inventory)
    {
        TrophyEntry entry = new TrophyEntry();
        entry.card = monster.data;
        entry.origin = DeckOrigin.Monster;
        inventory.Add(entry);
    }

    public BaseTaskCard ChooseCardForMonster(List<BaseTaskCard> adventureCards)
    {
        var withFreeSlot = adventureCards.FindAll(c =>
            c.tasksRows.Exists(r => r.isMonsterSpawnableOn) && CountOn(c) == 0);

        if (withFreeSlot.Count > 0)
            return withFreeSlot[Random.Range(0, withFreeSlot.Count)];

        BaseTaskCard best = null;
        foreach (var c in adventureCards)
            if (best == null || CountOn(c) < CountOn(best))
                best = c;

        return best;
    }
    public void ReturnToDrawPile(BaseMonster monster)
    {
        if (monster == null) return;
        drawPile.Add(monster);
    }


}
