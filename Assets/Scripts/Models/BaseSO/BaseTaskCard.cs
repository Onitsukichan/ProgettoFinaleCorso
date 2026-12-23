using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseTaskCard : BaseCard
{
    [SerializeField]
    public BaseEffect cardOptionalEffect = null;
    [SerializeField]
    public int nrOfThrophies;
    [SerializeField]
    public List<GroupOfTasks> tasksRows = new List<GroupOfTasks>();

}

