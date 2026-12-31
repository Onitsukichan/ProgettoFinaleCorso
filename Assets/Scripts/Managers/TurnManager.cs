using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurnManager : MonoBehaviour
{
    public static TurnManager Instance { get; private set; }

    public HourOfClock CurrentHour { get; private set; }
    public int TurnNumber { get; private set; }

    public int DayNumber { get; private set; }
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void StartGame() { TurnNumber = 0; CurrentHour = HourOfClock.Midnight; }

    public void AdvanceClock()
    {

        int next = ((int)CurrentHour + 1) % 4;
        CurrentHour = (HourOfClock)next;
        //OnHourChanged?.Invoke(CurrentHour);
    }

    public void EndTurn()
    {
        AdvanceClock();
        TurnNumber++;

        if (CurrentHour == HourOfClock.Midnight)
        {
            DayNumber++;
            GameEvents.Hub?.Midnight?.Raise(GameContextBuilder.Build());
            //TODO rimuovere
            EventManager.Instance?.FireMidnightEffects();
        }
    }
    public string GetCurrentHourText()
    {

        return "L'orologio segna le " + CurrentHour.ToString();
    }
}
