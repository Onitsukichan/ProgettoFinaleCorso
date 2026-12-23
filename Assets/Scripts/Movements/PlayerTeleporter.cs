using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerTeleporter : MonoBehaviour
{
    public Rigidbody playerRb;

    public void TeleportTo(RoomAnchor anchor)
    {
        if (anchor == null || anchor.spawnPoint == null)
        {
            Debug.LogError("PlayerTeleporter: anchor o spawnPoint mancante.");
            return;
        }

        playerRb.velocity = Vector3.zero;
        playerRb.angularVelocity = Vector3.zero;

        playerRb.position = anchor.spawnPoint.position;
        playerRb.rotation = anchor.spawnPoint.rotation;
    }
}
