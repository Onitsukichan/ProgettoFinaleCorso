using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HalfTaskIconView : MonoBehaviour
{
    [SerializeField] private Image leftSymbol;
    [SerializeField] private Image rightSymbol;
    [SerializeField] private TMP_Text requiredAmount1;
    [SerializeField] private TMP_Text requiredAmount2;

    public void Bind(SingleTask up,int amountUp, SingleTask bottom, int amountBottom)
    {
        if (leftSymbol != null) leftSymbol.sprite = TaskSprites.Get(up);
        if (rightSymbol != null && bottom != SingleTask.NONE) rightSymbol.sprite = TaskSprites.Get((SingleTask)bottom);

        bool show1 = amountUp != 0;
        requiredAmount1.gameObject.SetActive(show1);
        if (show1) requiredAmount1.text = amountUp.ToString();

        bool show2 = amountBottom != 0;
        requiredAmount2.gameObject.SetActive(show2);
        if (show2) requiredAmount2.text = amountBottom.ToString();

    }
}
