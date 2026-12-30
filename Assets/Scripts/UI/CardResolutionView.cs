using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardResolutionView : MonoBehaviour
{
    [SerializeField]
    private CardResolutionManager manager;
    [SerializeField]
    private Transform diceParent;
    [SerializeField]
    private Transform cellsParent;
    [SerializeField]
    private GameObject dieButtonPrefab;
    [SerializeField]
    private GameObject cellPrefab;
    [SerializeField]
    private Button failureButton;
    [SerializeField]
    private Button focusButton;
    [SerializeField]
    private Transform parentAdvCard;


    private readonly List<DieView> dieViews = new List<DieView>();
    private readonly List<TaskCellView> cellViews = new List<TaskCellView>();

    private void Awake()
    {
        if (failureButton != null) failureButton.onClick.AddListener(() => manager.DeclareFailure());
        if (focusButton != null) focusButton.onClick.AddListener(OnFocusClicked);
    }

    // Il focus ha bisogno di sapere quale dado conservare: se ne hai uno selezionato
    // lo conservi direttamente, altrimenti entri in modalità "scegli il dado".
    private void OnFocusClicked()
    {
        if (!manager.CanUseFocus) return;

        if (manager.SelectedDie != null) manager.UseFocus(manager.SelectedDie);
        else manager.EnterFocusSelection();
    }
    public void Bind(List<TaskInstance> cells, List<DieResult> dice, DieResult selected)
    {
        // dadi
        foreach (var v in dieViews) Destroy(v.gameObject);
        dieViews.Clear();
        diceParent.gameObject.SetActive(true);
        foreach (var d in dice)
        {
            if (d.state == DieState.CONSUMED || d.state == DieState.DISCARDED) continue;
            var go = Instantiate(dieButtonPrefab, diceParent);
            var dv = go.GetComponent<DieView>();
            dv.Setup(d, d == selected, () => {
                if (manager.IsDiscarding) manager.DiscardDie(d);
                else if (manager.IsChoosingFocus) manager.UseFocus(d);
                else manager.SelectDie(d);
            });
            dieViews.Add(dv);
        }

        // celle
        foreach (var v in cellViews) Destroy(v.gameObject);
        cellViews.Clear();
        cellsParent.gameObject.SetActive(true);
        foreach (var c in cells)
        {
            var go = Instantiate(cellPrefab, cellsParent);
            var cv = go.GetComponent<TaskCellView>();
            cv.Setup(c, () => manager.ClickCell(c), () => manager.UndoCell(c));  // ← qui
            cellViews.Add(cv);
        }
        if (failureButton != null) failureButton.interactable = manager.CanDeclareFailure;
        if (focusButton != null) focusButton.interactable = manager.CanUseFocus;
    }


    public void HideDiceSelection()
    {
        diceParent.gameObject.SetActive(false);
    }
    public void ShowDiceSelection()
    {

        diceParent.gameObject.SetActive(true);
    }
}