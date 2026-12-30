using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Elder Sign/Events/Event Hub", fileName = "EventHub")]
public class EventHub : ScriptableObject
{
    [SerializeField]
    private DoomAdvancedEvent doomAdvanced;
    [SerializeField]
    private MidnightEvent midnight;
    [SerializeField]
    private MonsterSpawnedEvent monsterSpawned;
    [SerializeField]
    private DiceRolledEvent diceRolled;
    [SerializeField]
    private AwakenedOlderOneEvent awakenedOlderOne;

    

    public DoomAdvancedEvent DoomAdvanced => doomAdvanced;
    public MidnightEvent Midnight => midnight;
    public MonsterSpawnedEvent MonsterSpawned => monsterSpawned;
    public DiceRolledEvent DiceRolled => diceRolled;
    public AwakenedOlderOneEvent AwakenedOlderOne => awakenedOlderOne;
}
