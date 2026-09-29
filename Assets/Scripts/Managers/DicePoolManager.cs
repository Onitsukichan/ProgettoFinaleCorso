using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DicePoolManager : MonoBehaviour
{
    [SerializeField]
    private int nrGreenDice = 6;
    [SerializeField]
    private bool isRedDicePresent = false;
    [SerializeField]
    private bool isYellowDicePresent = false;

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Press any key to make a throw");
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.anyKeyDown)
        {
            RollTheDicePool();
        }
    }


    private void RollTheDicePool()
    {

        GreenDice greenDice = ScriptableObject.CreateInstance<GreenDice>();
        for (int i = 0; i < nrGreenDice; i++)
        {
            greenDice.RollTheDie();
        }


        if (isRedDicePresent)
        {
            RedDice redDice = ScriptableObject.CreateInstance<RedDice>();
            redDice.RollTheDie();
        }
        if (isYellowDicePresent)
        {
            YellowDice yellowDice = ScriptableObject.CreateInstance<YellowDice>();
            yellowDice.RollTheDie();
        }
    }
}
