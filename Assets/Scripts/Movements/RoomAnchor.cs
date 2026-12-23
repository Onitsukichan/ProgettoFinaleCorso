using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomAnchor : MonoBehaviour
{
    public string roomId;              // "adventure", "otherworld"
    public Transform spawnPoint;       // dove appare il giocatore entrando
    public DiceTray diceTray;
    void OnValidate()
    {
        if (diceTray == null)
            diceTray = GetComponentInChildren<DiceTray>(true);
    }
}
