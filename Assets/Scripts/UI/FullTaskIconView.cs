using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FullTaskIconView : MonoBehaviour
{
    [SerializeField] private Image symbol;
    [SerializeField] private TMP_Text requiredAmount;

    public void Bind(SingleTask task, int investigations)
    {
        if (symbol != null) symbol.sprite = TaskSprites.Get(task);

        if (requiredAmount != null)
        {
            bool show = investigations > 0;
            requiredAmount.gameObject.SetActive(show);
            if (show) requiredAmount.text = investigations.ToString();
        }
    }
}
