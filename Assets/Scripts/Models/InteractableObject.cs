using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public abstract class InteractableObject : MonoBehaviour
{
    public TMP_Text InteractableLabel;
    public string InteractionPrompt { get; set; }

    public abstract void OnInteract();

    [ContextMenu("Interact")]
    void DebugInteract() => OnInteract();

    public void ShowPrompt()
    {
        InteractableLabel.text = InteractionPrompt;
        InteractableLabel.enabled = true;
    }

    public void HidePrompt()
    {

        InteractableLabel.enabled = false;
    }
}
