using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TaskCellView : MonoBehaviour
{
    [SerializeField] private TMP_Text label;
    [SerializeField] private Image background;

    public void Setup(TaskInstance cell, System.Action onClick, System.Action onUndo)
    {
        label.text = BuildLabel(cell);

        background.color = cell.resolved ? Color.green
                         : cell.assigned.Count > 0 ? Color.yellow
                         : Color.gray;

        var btn = GetComponent<Button>();
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() => onClick());
    }

    private string BuildLabel(TaskInstance t)
    {
        string sym = t.IsHalf
            ? $"{t.data.simbolA}/{t.data.simbolB}"
            : t.data.simbolA.ToString();

        if (t.resolved) return $"{sym} OK";
        if (t.data.amountA <= 1 && !t.IsHalf) return sym;
        return $"{sym} {t.SumA}/{t.data.amountA}";
    }
}
