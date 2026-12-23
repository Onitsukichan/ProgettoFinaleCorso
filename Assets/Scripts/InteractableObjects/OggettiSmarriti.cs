using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OggettiSmarriti : InteractableObject
{
    
    private void Awake()
    {
        InteractionPrompt = "(E) Cerca tra gli oggetti smarriti";
    }


    public override void OnInteract()
    {
        Debug.Log("WIP: funzione in sviluppo");
    }

}
