using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Computer : InteractableObject
{
    
    private void Awake()
    {
        InteractionPrompt = "(E) Compra un souvenir";
    }


    public override void OnInteract()
    {
        Debug.Log("WIP: funzione in sviluppo");
    }

}
