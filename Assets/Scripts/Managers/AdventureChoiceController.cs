using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AdventureChoiceController : MonoBehaviour
{
    [SerializeField] private PlayerTeleporter teleporter;
    [SerializeField] private bool filterByDoorType = true;
    [SerializeField] private GameObject resolutionPanel;
    private readonly List<BaseTaskCard> current = new List<BaseTaskCard>();

    public void OpenChoice(RoomAnchor destination, bool isOtherworldDoor = false)
    {
        var decks = DeckManager.Instance;
        if (decks == null) return;

        foreach (var slot in decks.AdventureCardsInPlay)
        {
            if (slot.card is not BaseAdventureCard card) continue;
            if (filterByDoorType && card.otherworldCard != isOtherworldDoor) continue;
            current.Add(card);
        }
        Debug.Log($"[Choice] Instance={(DeckManager.Instance == null ? "NULL" : "ok")} " +
          $"inPlay={(DeckManager.Instance != null ? DeckManager.Instance.AdventureCardsInPlay.Count.ToString() : "-")} " +
          $"ui={(ChoiceListUI.Instance == null ? "NULL" : "ok")}");
        ChoiceListUI.Instance.Open(current,  index => OnChosen(current[index], destination));
    }

    private void OnChosen(BaseTaskCard card, RoomAnchor destination)
    {
        if (card == null) return;

        var selection = AdventureSelectionManager.Instance;
        selection.Select(card);
        selection.LockRoom();

        LogTasks(card);
        AdventureRoomManager.Instance?.PopulateRoom(card);

        if (teleporter != null && destination != null)
            teleporter.TeleportTo(destination);
        if(card is BaseAdventureCard adv) { 
            resolutionPanel.SetActive(true);
            var dice = DicePoolManager.Instance.LastResults
                .Select(f => new DieResult { face = f, state = DieState.AVAILABLE })
                .ToList();

            CardResolutionManager.Instance.BeginResolution(adv, dice);
        }
    }

    public void LogTasks(BaseTaskCard card)
    {
        if (card == null) return;

        bool otherworld = card is BaseAdventureCard a && a.otherworldCard;
        Debug.Log($"[Task] Carta: {card.displayName} ({(otherworld ? "Otherworld" : "Adventure")})");

        for (int r = 0; r < card.tasksRows.Count; r++)
        {
            var row = card.tasksRows[r];
            for (int i = 0; i < row.listTasks.Count; i++)
            {
                var t = row.listTasks[i];
                Debug.Log($"  Riga {r} task {i}: {t.simbolA} / {t.simbolB} mostro={row.isMonsterSpawnableOn}");
            }
        }

        Debug.Log($"  Trofei: {card.nrOfThrophies}");

        if (card is BaseAdventureCard adv)
        {
            for (int i = 0; i < adv.penalities.Count; i++)
                Debug.Log($"  Penalità[{i + 1}]: {adv.penalities[i]}");
            for (int i = 0; i < adv.prizes.Count; i++)
                Debug.Log($"  Premi[{i + 1}]: {adv.prizes[i]}");
        }
    }
}
