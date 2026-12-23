using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorTrigger : InteractableObject
{
    [SerializeField] private RoomAnchor destination;
    [SerializeField] private bool isOtherworldDoor;  // la stanza tiradadi

    [SerializeField] private PlayerTeleporter teleporter;
    private bool used;

    private void Awake()
    {
        if(destination != null && destination.roomId == "Studio")
        {
            InteractionPrompt = "(E) Torna nello studio";
        } else
        {
            InteractionPrompt = "(E) Vai all'avventura";
        }
        
    }

    public override void OnInteract()
    {
        if (used) return;

        if (destination != null && destination.roomId != "Studio") { 
                var controller = FindObjectOfType<AdventureChoiceController>();
            if (controller == null) { Debug.LogWarning("[DoorTrigger] AdventureChoiceController non in scena"); return; }
            controller.OpenChoice(destination);
        } else
        {

            if (teleporter != null && destination != null)
                teleporter.TeleportTo(destination);
        }
    }

    // chiamato dalla UI quando la scelta è confermata
    public void MarkUsed() => used = true;
}
