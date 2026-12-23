using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OtherworldPortal : MonoBehaviour
{
    [SerializeField] private GameObject portalVisual;
    [SerializeField] private Collider portalCollider;

    private void OnEnable()
    {
        if (DeckManager.Instance != null)
            DeckManager.Instance.OnOtherworldPresenceChanged += SetVisible;
    }

    private void OnDisable()
    {
        if (DeckManager.Instance != null)
            DeckManager.Instance.OnOtherworldPresenceChanged -= SetVisible;
    }

    private void Start()
    {
        if (DeckManager.Instance != null)
        {
            DeckManager.Instance.OnOtherworldPresenceChanged += SetVisible;
            SetVisible(DeckManager.Instance.OtherworldCardsInPlay.Count > 0);
        }
    }
    private void OnDestroy()
    {
        if (DeckManager.Instance != null)
            DeckManager.Instance.OnOtherworldPresenceChanged -= SetVisible;
    }
    private void SetVisible(bool visible)
    {
        if (portalVisual != null) portalVisual.SetActive(visible);
        if (portalCollider != null) portalCollider.enabled = visible;
    }
}