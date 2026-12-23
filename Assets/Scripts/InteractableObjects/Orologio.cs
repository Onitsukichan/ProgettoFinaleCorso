using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Orologio : InteractableObject
{
    
    private void Awake()
    {
        InteractionPrompt = "(E) Controlla l'ora";
    }


    public override void OnInteract()
    {
        Debug.Log("WIP: funzione in sviluppo");
    }

}
