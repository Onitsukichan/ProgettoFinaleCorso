#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class TestCardGenerator
{
    private const string Folder = "Assets/ScriptableObjects/Cards/Test";

    [MenuItem("Elder Sign/Genera carte di test")]
    public static void Generate()
    {
        if (!Directory.Exists(Folder))
            Directory.CreateDirectory(Folder);

        var adventure = Create<BaseAdventureCard>("Test_Adventure_01");
        adventure.displayName = "Cripta Abbandonata";
        adventure.rulesText = "Testo descrittivo della carta blablabla nianlnala";
        adventure.nrOfThrophies = 2;
        adventure.otherworldCard = false;
        adventure.isTasksToDoInOrder = true;
        adventure.prizes = new List<RewardPenality> { RewardPenality.ALLY, RewardPenality.ELDER_SIGN, RewardPenality.CLUE };

        adventure.penalities = new List<RewardPenality> { RewardPenality.DOOM, RewardPenality.GATE,RewardPenality.SANITY };
        adventure.tasksRows = new List<GroupOfTasks>
        {
            Row(SingleTask.SANITY, 1, SingleTask.NONE, 0, true),
            Row(SingleTask.TENTACLES, 1, SingleTask.NONE, 0, false),
            Row(SingleTask.SKULL, 1, SingleTask.NONE, 0, false),
        };
        EditorUtility.SetDirty(adventure);

        var otherworld = Create<BaseAdventureCard>("Test_Otherworld_01");
        otherworld.displayName = "Soglia di R'lyeh";
        otherworld.rulesText = "Testo descrittivo della carta otherworld";
        otherworld.nrOfThrophies = 1;
        otherworld.otherworldCard = true;
        otherworld.isTasksToDoInOrder = false;
        otherworld.prizes = new List<RewardPenality> { RewardPenality.ALLY, RewardPenality.ELDER_SIGN, RewardPenality.CLUE };

        otherworld.penalities = new List<RewardPenality> { RewardPenality.DOOM, RewardPenality.STAMINA, RewardPenality.MONSTER };
        otherworld.tasksRows = new List<GroupOfTasks>
        {
            Row(SingleTask.TENTACLES, 1, SingleTask.SANITY, 1, true),
            Row(SingleTask.PARCHMENT, 1, SingleTask.CLOCK, 1, false),
        };
        EditorUtility.SetDirty(otherworld);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"[Test] Carte generate in {Folder}");
    }

    private static GroupOfTasks Row(SingleTask a, int amountA, SingleTask b, int amountB, bool monsterSpawnable)
    {
        return new GroupOfTasks
        {
            listTasks = new List<BaseTask> { MakeTask(a, amountA, b, amountB) },
            orderIndex = 0,
            isMonsterSpawnableOn = monsterSpawnable
        };
    }

    private static BaseTask MakeTask(SingleTask a, int amountA, SingleTask b, int amountB)
    {
        var task = ScriptableObject.CreateInstance<BaseTask>();
        task.simbolA = a;
        task.amountA = amountA;
        task.simbolB = b;
        task.amountB = amountB;
        return task;
    }

    private static T Create<T>(string name) where T : ScriptableObject
    {
        string path = $"{Folder}/{name}.asset";
        var existing = AssetDatabase.LoadAssetAtPath<T>(path);
        if (existing != null) return existing;

        var asset = ScriptableObject.CreateInstance<T>();
        AssetDatabase.CreateAsset(asset, path);
        return asset;
    }
}
#endif