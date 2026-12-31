using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Lista di scelte generica. Non conosce il dominio: mostra etichette
/// e restituisce l'indice selezionato.
/// </summary>
public class ChoiceListUI : MonoBehaviour
{
    public static ChoiceListUI Instance { get; private set; }

    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Transform contentParent;
    [SerializeField] private GameObject adventureSlotPrefab;
    [SerializeField] private GameObject otherworldSlotPrefab;
    [SerializeField] private Button backButton;
    
    [SerializeField] private GameObject labelSlotPrefab;   // es. BTN_ScegliCarta

    public static bool IsOpen { get; private set; }

    private System.Action<int> onChosen;
    private readonly List<GameObject> spawned = new();

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        if (backButton != null) backButton.onClick.AddListener(Close);
    }
    public void Open(List<string> labels, System.Action<int> callback)
    {
        onChosen = callback;
        Clear();

        for (int i = 0; i < labels.Count; i++)
        {
            if (labelSlotPrefab == null)
            {
                Debug.LogWarning("[ChoiceListUI] labelSlotPrefab mancante");
                continue;
            }

            var slot = Instantiate(labelSlotPrefab, contentParent);
            spawned.Add(slot);

            var text = slot.GetComponentInChildren<TMP_Text>(true);
            if (text != null) text.text = labels[i];

            int index = i;
            var btn = slot.GetComponentInChildren<Button>(true);
            if (btn != null) btn.onClick.AddListener(() => Choose(index));
        }

        IsOpen = true;
        if (panelRoot != null) panelRoot.SetActive(true);
    }
    public void Open(List<BaseTaskCard> cards, System.Action<int> callback)
    {
        onChosen = callback;
        Clear();

        for (int i = 0; i < cards.Count; i++)
        {
            var card = cards[i];
            bool isOtherworld = card is BaseAdventureCard adv && adv.otherworldCard;

            var prefab = isOtherworld ? otherworldSlotPrefab : adventureSlotPrefab;
            if (prefab == null)
            {
                Debug.LogWarning($"[ChoiceListUI] prefab mancante per {(isOtherworld ? "otherworld" : "adventure")}");
                continue;
            }

            var slot = Instantiate(prefab, contentParent);
            spawned.Add(slot);

            var view = slot.GetComponentInChildren<CardView>(true);
            if (view != null) view.Bind(card);
            else Debug.LogWarning($"[ChoiceListUI] nessun CardView nello slot {prefab.name}");

            int index = i;   // copia locale, altrimenti la closure cattura la variabile del ciclo
            var btn = slot.GetComponentInChildren<Button>(true);
            if (btn != null) btn.onClick.AddListener(() => Choose(index));
        }
        IsOpen = true;
        if (panelRoot != null) panelRoot.SetActive(true);
    }

    private void Choose(int index)
    {
        var cb = onChosen;
        Close();
        cb?.Invoke(index);
    }

    public void Close()
    {
        IsOpen = false;
        Clear();
        if (panelRoot != null) panelRoot.SetActive(false);
    }

    private void Clear()
    {
        foreach (var go in spawned)
            if (go != null) Destroy(go);
        spawned.Clear();
    }
}