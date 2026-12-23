using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AdventureRoomManager : MonoBehaviour
{
    public static AdventureRoomManager Instance { get; private set; }

    [SerializeField] private Transform monsterSpawnParentAdventure;
    [SerializeField] private Transform monsterSpawnParentOtherworld;

    private readonly Dictionary<MonsterInstance, GameObject> visuals
        = new Dictionary<MonsterInstance, GameObject>();

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void PopulateRoom(BaseTaskCard card) {
        var registry = MonsterRegistry.Instance;
        if (registry == null) return;

        ClearRoom();

        var onCard = registry.GetMonstersOn(card);
        if (onCard == null || onCard.Count == 0) return;

        Transform parent = (card is BaseAdventureCard adv && adv.otherworldCard)
            ? monsterSpawnParentOtherworld
            : monsterSpawnParentAdventure;

        if (parent == null) return;

        foreach (var instance in onCard)
            SpawnMonsterVisual(instance, parent);
    }
    public void ClearRoom() {
        foreach (var kvp in visuals)
            if (kvp.Value != null) Destroy(kvp.Value);

        visuals.Clear();
    }
    private void SpawnMonsterVisual(MonsterInstance monster, Transform parent)
    {
        if (monster == null || monster.data == null || monster.data.prefabMonsterToSpawn == null)
            return;
        if (visuals.ContainsKey(monster))
            return;

        var go = Instantiate(monster.data.prefabMonsterToSpawn, parent);
        // TODO: posizionamento nello spazio
        visuals[monster] = go;
    }
    public void RemoveMonsterVisual(MonsterInstance m)
    {
        if (m != null && visuals.TryGetValue(m, out var go))
        {
            Debug.Log("Despawn monsters");
            if (go != null) Destroy(go);
            visuals.Remove(m);
        }
    }
}
