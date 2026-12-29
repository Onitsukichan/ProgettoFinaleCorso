using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class SOCreator
{
    private const string Root = "Assets/ScriptableObjects";

    [MenuItem("Elder Sign/Create/Effect")]
    private static void CreateEffect() => Create<BaseEffect>("Effects", "NewEffect");


    [MenuItem("Elder Sign/Create/Adventure Card")]
    private static void CreateAdventureCard() => Create<BaseAdventureCard>("Cards/Adventure", "NewAdventureCard");

    [MenuItem("Elder Sign/Create/Mythos Card")]
    private static void CreateMythosCard() => Create<MythosCard>("Cards/Mythos", "NewMythosCard");

    [MenuItem("Elder Sign/Create/Monster")]
    private static void CreateMonster() => Create<BaseMonster>("Monsters", "NewMonster");

    [MenuItem("Elder Sign/Create/Older One")]
    private static void CreateOlderOne() => Create<BaseOlderOne>("OlderOnes", "NewOlderOne");

    [MenuItem("Elder Sign/Create/Item")]
    private static void CreateItem() => Create<BaseItem>("Items", "NewItem");

    [MenuItem("Elder Sign/Create/Player")]
    private static void CreatePlayer() => Create<BasePlayer>("Players", "NewPlayer");

    [MenuItem("Elder Sign/Create/Base Task")]
    private static void CreateTask() => Create<BaseTask>("Cards/Tasks", "NewTask");


    private static void Create<T>(string folder, string baseName) where T : ScriptableObject
    {
        var dir = $"{Root}/{folder}";
        if (!AssetDatabase.IsValidFolder(dir))
        {
            Directory.CreateDirectory(dir);
            AssetDatabase.Refresh();
        }

        var path = AssetDatabase.GenerateUniqueAssetPath($"{dir}/{baseName}.asset");
        var asset = ScriptableObject.CreateInstance<T>();
        AssetDatabase.CreateAsset(asset, path);
        AssetDatabase.SaveAssets();

        Selection.activeObject = asset;
        EditorGUIUtility.PingObject(asset);
        SOEditorPopup.Open(asset);
    }
}
