using System.Collections;
using System.Collections.Generic;
using UnityEditor.U2D.Aseprite;
using UnityEngine;
using UnityEngine.UI;

public class RowView : MonoBehaviour
{
    [SerializeField] private Transform taskParent;
    [SerializeField] private Image borderMonster;
    [SerializeField] private GameObject orderIndicator;   // solo su Riga1, sugli altri lasciato vuoto


    public Transform TaskParent => taskParent;

    public void Bind(GroupOfTasks rowData)
    {
        bool show = false;

        show = rowData.isMonsterSpawnableOn;
        borderMonster.enabled = show;
        
        if (rowData.listTasks.Count == 0 && !show)
        {
            taskParent.gameObject.SetActive(false);
        } else
        {
            taskParent.gameObject.SetActive(true);
        }
    }

    public void SetOrderIndicator(bool show)
    {
        if (orderIndicator != null) orderIndicator.SetActive(show);
    }

    public void ClearTasks()
    {
        if (taskParent == null) return;
        for (int i = taskParent.childCount - 1; i >= 0; i--)
            Destroy(taskParent.GetChild(i).gameObject);
    }
}
