using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoardGrandeAntico : InteractableObject
{
    
    private void Awake()
    {
        InteractionPrompt = "(E) Controlla le informazioni del Grande Antico";
    }


    public override void OnInteract()
    {
        Debug.Log("WIP: funzione in sviluppo");
    }

}
