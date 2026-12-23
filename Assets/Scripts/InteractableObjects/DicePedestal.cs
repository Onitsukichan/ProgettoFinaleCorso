using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DicePedestal : InteractableObject
{
    
    public RoomAnchor roomAnchor;

    private void Awake()
    {
        InteractionPrompt = "(E) Tira i dadi";
    }


    public override void OnInteract()
    {
        var pool = DicePoolManager.Instance;
        var sel = AdventureSelectionManager.Instance;
        var res = CardResolutionManager.Instance;

        if (sel == null || !sel.HasSelection)
        {
            Debug.LogWarning("Seleziona prima una carta avventura.");
            return;
        }

        if (pool.IsRolling || res.CanReroll ) return;

        pool.SetActiveTray(roomAnchor);
        pool.ThrowDice();
    }

}
