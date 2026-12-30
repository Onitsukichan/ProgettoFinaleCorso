using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GameEvents
{
    private static EventHub hub;

    public static EventHub Hub => hub;
    public static void SetHub(EventHub h) => hub = h;
}
