using System.Collections.Generic;

public class TaskInstance
{
    public BaseTask data;
    public GroupOfTasks row;
    public int rowIndex;
    public bool costPaid;
    public bool resolved;
    public BaseMonster monster;
    public bool NeedsNoDie =>
        data.simbolA == SingleTask.CLOCK ||
        data.simbolA == SingleTask.SANITY ||
        data.simbolA == SingleTask.STAMINA ||
        data.simbolA == SingleTask.LOCK_GREEN ||
        data.simbolA == SingleTask.LOCK_RED ||
        data.simbolA == SingleTask.LOCK_YELLOW;
    public readonly List<DieResult> assigned = new List<DieResult>();

    public TaskInstance(BaseTask d, GroupOfTasks r, int rIdx)
    {
        data = d; row = r; rowIndex = rIdx;
    }

    public bool IsHalf => data.simbolB != SingleTask.NONE;

    public int SumA => SumFor(data.simbolA, data.amountA);
    public int SumB => IsHalf ? SumFor(data.simbolB, data.amountB) : 0;

    private int SumFor(SingleTask? symbol, int target)
    {
        if (symbol == null) return 0;
        int total = 0;
        foreach (var d in assigned)
        {
            if (d.IsJolly) return target;   // jolly = copre tutto
            if (d.TaskSymbol == symbol) total += ValueOf(d, symbol.Value);
        }
        return total;
    }

    public static int ValueOf(DieResult die, SingleTask symbol)
    {
        if (symbol == SingleTask.INVESTIGATION) return DiceFaceMapper.ClueAmount(die.face);
        return 1;
    }

    public bool CanAccept(DieResult die)
    {
        if (resolved) return false;
        if (die.state != DieState.AVAILABLE) return false;
        if (die.IsJolly) return true;

        var sym = die.TaskSymbol;
        if (sym == null) return false;

        if (IsHalf) return sym == data.simbolA || sym == data.simbolB;
        return sym == data.simbolA;
    }

    public bool TryAdd(DieResult die)
    {
        if (!CanAccept(die)) return false;

        assigned.Add(die);
        die.state = DieState.CONSUMED;

        // basta UNO dei due lati
        bool doneA = SumA >= data.amountA;
        bool doneB = IsHalf && SumB >= data.amountB;

        if (doneA || doneB) resolved = true;
        return true;
    }

    public void RemoveLast()
    {
        if (assigned.Count == 0) return;
        var last = assigned[assigned.Count - 1];
        assigned.RemoveAt(assigned.Count - 1);
        last.state = DieState.AVAILABLE;
        resolved = false;
    }
}