using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sofa : InteractableObject
{
    
    private void Awake()
    {
        InteractionPrompt = "(E) Riposa";
    }


    public override void OnInteract()
    {
        Debug.Log("WIP: funzione in sviluppo");
    }

}
