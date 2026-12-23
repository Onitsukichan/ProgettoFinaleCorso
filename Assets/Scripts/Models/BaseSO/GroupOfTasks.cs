using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class GroupOfTasks
{
    public List<BaseTask> listTasks = new List<BaseTask>();
    public int orderIndex;
    public bool isMonsterSpawnableOn;
}
