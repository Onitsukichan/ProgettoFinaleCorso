using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiceReader : MonoBehaviour
{
    [Tooltip("Un transform per faccia, figlio del dado, a 0.5 dal centro lungo la normale della faccia.")]
    public Transform[] faceMarkers = new Transform[6];

    [Tooltip("Il dado logico che questo prefab rappresenta (GreenDice, RedDice, YellowDice).")]
    public BaseDice diceData;
    [Tooltip("Sotto questa velocità il dado è considerato fermo.")]
    public float restThreshold = 0.05f;
    public int spawnIndex = -1;   
    Rigidbody rb;
    public DieState state = DieState.AVAILABLE;
    public DiceColor color = DiceColor.GREEN;
    public bool IsRollable => state == DieState.AVAILABLE;
    void Awake() => rb = GetComponent<Rigidbody>();

    public bool IsAtRest()
    {
        if (rb == null) return true;
        return rb.velocity.sqrMagnitude < restThreshold * restThreshold
            && rb.angularVelocity.sqrMagnitude < restThreshold * restThreshold;
    }

    public int GetTopFaceIndex()
    {
        if (faceMarkers == null || faceMarkers.Length < 6) return -1;

        int best = -1;
        float bestY = float.NegativeInfinity;

        for (int i = 0; i < 6; i++)
        {
            if (faceMarkers[i] == null) continue;
            float y = faceMarkers[i].position.y;
            if (y > bestY) { bestY = y; best = i; }
        }

        return best;
    }

    /// <summary>Faccia risultante dalla simulazione fisica, oppure null se i dati mancano.</summary>
    public DiceFace? ReadResult()
    {
        int index = GetTopFaceIndex();
        if (index < 0 || diceData == null) return null;

        var faces = diceData.Faces;
        if (faces == null || index >= faces.Count)
        {
            Debug.LogError($"{name}: indice {index} fuori dalla lista Faces ({faces?.Count ?? 0}).");
            return null;
        }

        return faces[index];
    }
}
