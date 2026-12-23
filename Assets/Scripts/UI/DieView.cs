using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DieView : MonoBehaviour
{
    [SerializeField] private TMP_Text label;
    [SerializeField] private Image background;

    public void Setup(DieResult die, bool selected, System.Action onClick)
    {
        label.text = die.face.ToString();
        background.color = selected ? Color.yellow : Color.white;

        var btn = GetComponent<Button>();
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() => onClick());
    }
}
