using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TaskIconView : MonoBehaviour
{
    [SerializeField] private GameObject prefabHalfIcon;   // mezza icona (metà sinistra o destra)
    [SerializeField] private GameObject prefabFullIcon;   // icona intera
    [SerializeField] private Transform iconParent;

    private GameObject current;

    public void Bind(BaseTask task)
    {
        if (current != null) Destroy(current);
        current = null;

        if (task == null) return;

        bool isHalf = task.simbolB != SingleTask.NONE; ;
        var prefab = isHalf ? prefabHalfIcon : prefabFullIcon;
        if (prefab == null) return;

        current = Instantiate(prefab, iconParent != null ? iconParent : transform);

        if (isHalf)
        {
            var view = current.GetComponent<HalfTaskIconView>();
            if (view != null) view.Bind(task.simbolA, task.amountA, task.simbolB, task.amountB);
        }
        else
        {
            var view = current.GetComponent<FullTaskIconView>();
            if (view != null) view.Bind(task.simbolA, task.amountA);
        }
    }

    
}
