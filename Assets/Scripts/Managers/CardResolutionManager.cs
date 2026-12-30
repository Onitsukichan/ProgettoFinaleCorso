using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CardResolutionManager : MonoBehaviour
{
    private static CardResolutionManager instance;

    [SerializeField]
    private CameraManager cameraManager;
    public static CardResolutionManager Instance { get => instance; private set => instance = value; }
    [SerializeField]
    private CardResolutionView view;


    private BaseAdventureCard card;
    private List<TaskInstance> cells = new List<TaskInstance>();
    private readonly List<DieResult> dice = new List<DieResult>();
    private DieResult selectedDie;
    private int currentRowIndex = 0;
    private bool costsPaid = false;
    private bool rollConsumed = false;        // il ritiro di questo tiro è già stato fatto
    private bool rollFailed = false;           // il giocatore ha dichiarato fallito questo tiro
    private bool taskAssignedThisRoll = false; // almeno una task risolta con dado in questo tiro
    private bool focusUsedThisRoll = false;
    private bool discardPending = false;  // focus fatto, manca lo scarto
    // ---------- COMPLETAMENTO ----------
    private bool IsCardComplete => cells.Count > 0 && cells.TrueForAll(c => c.resolved || c.NeedsNoDie);

    void Awake()
    {
        // Se esiste già un'istanza diversa da questa, distruggi il duplicato
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

    }

    private void Start()
    {
        var hub = GameEvents.Hub;
        if (hub == null) { Debug.LogError("[CardResolution] EventHub mancante."); return; }
        hub.DiceRolled.Subscribe(OnDiceRolled);
    }
   
    private void OnDiceRolled(GameContext ctx)
    {
        if (view == null || !view.gameObject.activeInHierarchy) return;
        view.ShowDiceSelection();
    }

    void OnDestroy()
    {
        GameEvents.Hub?.DiceRolled?.Unsubscribe(OnDiceRolled);
        // Evita che una Instance "morta" resti appesa
        if (Instance == this) Instance = null;
    }
    public void BeginResolution(BaseAdventureCard c, List<DieResult> rolled)
    {
        card = c;
        currentRowIndex = 0;
        costsPaid = false;
        rollFailed = false;
        rollConsumed = false;
        taskAssignedThisRoll = false;
        focusUsedThisRoll = false;
        discardPending = false;

        focusPending = false;
        dice.Clear();
        if (rolled != null) dice.AddRange(rolled);
        cells = BuildCells(c);
        selectedDie = null;
        view.HideDiceSelection();
        Debug.Log($"[Resolution] Begin su {card.name}, dadi={dice.Count}, celle={cells.Count}");
        Refresh();
    }

    public void SelectDie(DieResult die)
    {
        PrepareNewRollIfNeeded();
        if (die.state != DieState.AVAILABLE && die.state != DieState.FOCUSED) return;
        selectedDie = die;
        Refresh();
    }

    public void ClickCell(TaskInstance cell)
    {

        PrepareNewRollIfNeeded();
        if (rollConsumed || cell.resolved) return;

        if (cell.NeedsNoDie)
        {
            cell.resolved = true;
            ApplyCost(cell);          // scala sanità/stamina, avanza l'orologio
            Refresh();
            CheckCompleted();
            return;
        }

        if (selectedDie == null) return;
        if (!cell.TryAdd(selectedDie)) return;

        selectedDie = null;
        rollFailed = false;                  // almeno una task risolta con dado
        taskAssignedThisRoll = true;
        Refresh();
        CheckCompleted();
    }

    // undo: click destro o bottone "annulla"
    public void UndoCell(TaskInstance cell)
    {
        cell.RemoveLast();
        Refresh();
    }

    // Click su un dado mentre discardPending: quello è il dado scartato.
    public void DiscardDie(DieResult die)
    {
        if (!discardPending) return;
        if (die == null || die.state != DieState.AVAILABLE) return;

        die.state = DieState.DISCARDED;
        discardPending = false;
        selectedDie = null;
        Refresh();
    }

    public bool CanReroll =>
        !discardPending &&
        !IsCardComplete &&
        rollConsumed;
    // ---------- RITIRO ----------
    public void Reroll()
    {
        if (!CanReroll) return;
        if (!rollFailed && !taskAssignedThisRoll) return;   // niente esito, niente ritiro

        var rerollable = dice.Where(d => d.state == DieState.AVAILABLE).ToList();
        if (rerollable.Count == 0) return;

        DicePoolManager.Instance?.RerollDice(rerollable);
    }
    private void CheckCompleted()
    {
        CheckRows();

        if (!IsCardComplete) return;

        if (card == null || !card.isTasksToDoInOrder) PayAllCostsOnce();

        Debug.Log($"[Card] {card.name} risolta");
        cameraManager.Release();
        view.gameObject.SetActive(false);
    }
    private void CheckRows()
    {
        if (cells == null || cells.Count == 0) return;

        if (card != null && card.isTasksToDoInOrder)
        {
            CheckRowsInOrder();
            return;
        }

        // --- fuori ordine ---
        // le task con dadi devono essere tutte risolte
        bool allDiceDone = cells.TrueForAll(c => c.NeedsNoDie || c.resolved);
        if (!allDiceDone) return;

        PayAllCostsOnce();
    }
    private void CheckRowsInOrder()
    {
        var rowIndices = new List<int>();
        foreach (var c in cells)
            if (!rowIndices.Contains(c.rowIndex)) rowIndices.Add(c.rowIndex);
        rowIndices.Sort();

        while (currentRowIndex < rowIndices.Count)
        {
            int r = rowIndices[currentRowIndex];
            var rowCells = cells.FindAll(c => c.rowIndex == r);

            if (!rowCells.TrueForAll(c => c.resolved || c.NeedsNoDie)) break;

            ApplyRowCosts(rowCells);
            currentRowIndex++;
        }
    }

    private void PayAllCostsOnce()
    {
        if (costsPaid) return;
        costsPaid = true;

        foreach (var c in cells)
        {
            if (c.NeedsNoDie) ApplyCost(c);
        }
    }
    private void ApplyRowCosts(List<TaskInstance> rowCells)
    {
        foreach (var c in rowCells)
        {
            if (c.costPaid || !c.NeedsNoDie) continue;
            ApplyCost(c);

            c.costPaid = true;
        }
    }
    private List<TaskInstance> BuildCells(BaseAdventureCard c)
    {
        var list = new List<TaskInstance>();
        for (int r = 0; r < c.tasksRows.Count; r++)
            foreach (var t in c.tasksRows[r].listTasks)
                if (t != null) list.Add(new TaskInstance(t, c.tasksRows[r], r));
        return list;
    }
    // aggiorna i dadi disponibili senza ricominciare la carta
    public void SetDice(List<DieResult> rolled)
    {
        if (rolled == null) return;

        if (dice.Count == rolled.Count)
        {
            for (int i = 0; i < dice.Count; i++)
            {
                dice[i].face = rolled[i].face;
                if (dice[i].state == DieState.AVAILABLE) dice[i].state = rolled[i].state;
            }
        }
        else
        {
            dice.Clear();
            dice.AddRange(rolled);
            foreach (var c in cells) c.assigned.Clear();
        }

        rollConsumed = true;   // questo tiro è chiuso: serve un nuovo esito prima di ritirare
        view.HideDiceSelection();
        selectedDie = null;
        Refresh();
    }
    private void PrepareNewRollIfNeeded()
    {
        if (!rollConsumed) return;
        rollConsumed = false;
        rollFailed = false;
        focusPending = false;
        taskAssignedThisRoll = false;
        focusUsedThisRoll = false;
        discardPending = false;
    }
    private void Refresh() => view?.Bind(cells, dice, selectedDie);

    private void ApplyCost(TaskInstance cell)
    {
        var t = cell.data;
        if (t.amountA != 0 && t.simbolA == SingleTask.SANITY) PlayerManager.Instance?.ChangeSanity(t.amountA);
        if (t.amountA != 0 && t.simbolA == SingleTask.STAMINA) PlayerManager.Instance?.ChangeStamina(t.amountA);
        if (t.amountA > 0 && t.simbolA == SingleTask.CLOCK) TurnManager.Instance?.AdvanceClock();
        //TODO liberare i dadi LOCKATI
    }

    public void DeclareFailure()
    {
        if (rollConsumed) return;
        if (rollFailed || taskAssignedThisRoll) return;
        if (IsCardComplete) return;

        rollFailed = true;
        Refresh();
    }
    public bool IsDiscarding => discardPending;
    public bool CanDeclareFailure => !rollConsumed && !rollFailed && !taskAssignedThisRoll && !IsCardComplete;
    public bool CanUseFocus => !rollConsumed && !focusUsedThisRoll && !discardPending && !IsCardComplete;
    public DieResult SelectedDie => selectedDie;


    private bool focusPending = false;   // focus premuto, manca la scelta del dado

    public void EnterFocusSelection()
    {
        if (!CanUseFocus) return;
        focusPending = true;
        selectedDie = null;
        Refresh();
    }

    public void UseFocus(DieResult dieToKeep)
    {
        if (!focusPending && !CanUseFocus) return;
        if (dieToKeep == null || dieToKeep.state != DieState.AVAILABLE) return;

        dieToKeep.state = DieState.FOCUSED;
        focusUsedThisRoll = true;
        focusPending = false;
        discardPending = true;
        selectedDie = null;
        Refresh();
    }
    public bool IsChoosingFocus => focusPending;
}