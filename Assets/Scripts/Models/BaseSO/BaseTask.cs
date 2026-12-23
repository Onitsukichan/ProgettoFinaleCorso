using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewTask", menuName = "Elder Sign/Base Task")]
public class BaseTask : ScriptableObject
{
    public SingleTask simbolA;
    public SingleTask simbolB; //può essere null se non è a metà
    public int amountA;
    public int amountB;

}
public enum SingleTask
{
    NONE = -1,                     // sentinella: nessun simbolo
    INVESTIGATION, PARCHMENT, TENTACLES, SKULL, CLOCK, SANITY, STAMINA, 
    LOCK_RED, LOCK_YELLOW, LOCK_GREEN
}

