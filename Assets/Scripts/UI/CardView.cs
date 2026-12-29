using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardView : MonoBehaviour
{
    [Header("1. Ritratto")]
    [SerializeField] private Image portrait;

    [Header("2. Trofei")]
    [SerializeField] private TMP_Text trophyCount;

    [Header("3. Nome")]
    [SerializeField] private TMP_Text cardName;

    [Header("4. Descrizione")]
    [SerializeField] private TMP_Text cardText;

    [Header("5. Effetto (Terrore / Mezzanotte)")]
    [SerializeField] private GameObject effectRoot;
    [SerializeField] private TMP_Text effectText;

    [Header("6-7. Righe task")]
    [SerializeField] private Transform row1Parent;
    [SerializeField] private Transform row2Parent;
    [SerializeField] private Transform row3Parent;
    [Header("8. Task per riga")]
    [SerializeField] private GameObject taskIconPrefab;

    [Header("9. Penalità")]
    [SerializeField] private Transform penaltiesParent;

    [Header("10. Reward")]
    [SerializeField] private Transform rewardsParent;


    [SerializeField] private GameObject rewardPenalityIconPrefab;

    private BaseTaskCard card;
    public BaseTaskCard Card => card;

    public void Bind(BaseTaskCard taskCard)
    {
        card = taskCard;
        if (card == null) return;

        BindPortrait(card);
        BindTrophies(card);
        BindName(card);
        BindDescription(card);
        BindEffect(card);
        BindRows(card);
        if(card is BaseAdventureCard adv) { 
            BindPenalties(adv);
            BindRewards(adv);
        }
    }

    // 1
    private void BindPortrait(BaseTaskCard c)
    {
        if (portrait == null) return;
        portrait.sprite = c is BaseAdventureCard adv ? adv.artwork : null;
        portrait.enabled = portrait.sprite != null;
    }

    // 2
    private void BindTrophies(BaseTaskCard c)
    {
        if (trophyCount != null) trophyCount.text = c.nrOfThrophies.ToString();
    }

    // 3
    private void BindName(BaseTaskCard c)
    {
        if (cardName != null) cardName.text = c.displayName;
    }

    // 4
    private void BindDescription(BaseTaskCard c)
    {
        if (cardText != null) cardText.text = c.rulesText;
    }

    // 5 — il blocco esiste solo se la carta ha un effetto
    private void BindEffect(BaseTaskCard c)
    {
        if (effectRoot == null || !(c is BaseAdventureCard adv)) return;
        BaseEffect effettoDaDescrivere = null;
        if (adv.cardOptionalEffect != null)
        {
            effettoDaDescrivere = adv.cardOptionalEffect;
        } else if (adv.midnightEffect != null) {
            effettoDaDescrivere = adv.midnightEffect;
        } else if (adv.terrorEffect != null) {
            effettoDaDescrivere = adv.terrorEffect;
        }
        bool hasEffect = effettoDaDescrivere != null;
        effectRoot.SetActive(hasEffect);
        if (!hasEffect) return;

        var advCard = (BaseAdventureCard)c;
        if (effectText != null) {
            effectText.text = effettoDaDescrivere.descriptionOfTheEffect;
        }
    }

    // 6-7-8
    private void BindRows(BaseTaskCard c)
    {
        if (row1Parent == null) return;

        bool inOrder = c is BaseAdventureCard adv && adv.isTasksToDoInOrder;

        BindRow(row1Parent, c, 0, inOrder);
        BindRow(row2Parent, c, 1, false);
        BindRow(row3Parent, c, 2, false);
    }
    private void BindRow(Transform rowParent, BaseTaskCard c, int index, bool showOrder)
    {
        if (rowParent == null) return;
        var rowView = rowParent.GetComponent<RowView>();
        if (rowView == null) return;

        rowView.SetOrderIndicator(showOrder);
        rowView.ClearTasks();
        Debug.Log($"[CardView] {c.displayName}: tasksRows={(c.tasksRows == null ? "NULL" : c.tasksRows.Count.ToString())}");
        if (index >= c.tasksRows.Count) return;
        var rowData = c.tasksRows[index];
        rowView.Bind(rowData);
        for (int t = 0; t < rowData.listTasks.Count; t++)
        {
            var icon = Instantiate(taskIconPrefab, rowView.TaskParent);
            var iconView = icon.GetComponent<TaskIconView>();
            if (iconView != null) iconView.Bind(rowData.listTasks[t]);
        }
    }
    // 9
    private void BindPenalties(BaseAdventureCard c)
    {
        if (penaltiesParent == null || rewardPenalityIconPrefab == null) return;

        foreach (Transform child in penaltiesParent)
            Destroy(child.gameObject);

        foreach (var penalty in c.penalities)
        {
            var icon = Instantiate(rewardPenalityIconPrefab, penaltiesParent);
            var view = icon.GetComponent<RewardPenalityIconView>();
            if (view != null) view.Bind(penalty);
        }
    }

    // 10
    private void BindRewards(BaseAdventureCard c)
    {
        if (rewardsParent == null || rewardPenalityIconPrefab == null) return;

        foreach (Transform child in rewardsParent)
            Destroy(child.gameObject);

        foreach (var reward in c.prizes)
        {
            var icon = Instantiate(rewardPenalityIconPrefab, rewardsParent);
            var view = icon.GetComponent<RewardPenalityIconView>();
            if (view != null) view.Bind(reward);
        }
    }
}