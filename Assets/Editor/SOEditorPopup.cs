using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public class SOEditorPopup : EditorWindow
{
    private ScriptableObject _asset;
    private UnityEditor.Editor _editor;
    private Vector2 _scroll;
    private string _name;
    private string _folder;
    private string _error;

    public static void Open(ScriptableObject asset)
    {
        var window = CreateInstance<SOEditorPopup>();
        window.titleContent = new GUIContent("Nuovo " + ObjectNames.NicifyVariableName(asset.GetType().Name));
        window._asset = asset;
        window._editor = UnityEditor.Editor.CreateEditor(asset);

        var path = AssetDatabase.GetAssetPath(asset);
        window._folder = Path.GetDirectoryName(path).Replace('\\', '/');
        window._name = Path.GetFileNameWithoutExtension(path);

        window.minSize = new Vector2(400, 480);
        window.ShowUtility();
        window.Focus();
    }

    private void OnGUI()
    {
        if (_asset == null || _editor == null)
        {
            Close();
            return;
        }

        EditorGUILayout.LabelField("Cartella", EditorStyles.miniLabel);
        using (new EditorGUI.DisabledScope(true))
            EditorGUILayout.TextField(_folder);

        GUI.SetNextControlName("assetName");
        EditorGUI.BeginChangeCheck();
        _name = EditorGUILayout.TextField("Nome asset", _name);
        if (EditorGUI.EndChangeCheck()) _error = null;

        EditorGUILayout.LabelField("Percorso", $"{_folder}/{_name}.asset", EditorStyles.miniLabel);

        if (!string.IsNullOrEmpty(_error))
            EditorGUILayout.HelpBox(_error, MessageType.Error);

        EditorGUILayout.Space();

        _scroll = EditorGUILayout.BeginScrollView(_scroll);
        _editor.OnInspectorGUI();
        EditorGUILayout.EndScrollView();

        EditorGUILayout.Space();
        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("Salva e chiudi"))
            {
                if (Save()) Close();
            }

            if (GUILayout.Button("Elimina asset"))
            {
                if (EditorUtility.DisplayDialog("Elimina asset", $"Eliminare {_asset.name}?", "Elimina", "Annulla"))
                {
                    var path = AssetDatabase.GetAssetPath(_asset);
                    DestroyImmediate(_editor);
                    _editor = null;
                    AssetDatabase.DeleteAsset(path);
                    Close();
                }
            }
        }

        if (Event.current.type == EventType.KeyDown &&
            (Event.current.keyCode == KeyCode.Return || Event.current.keyCode == KeyCode.KeypadEnter) &&
            GUI.GetNameOfFocusedControl() == "assetName")
        {
            Event.current.Use();
            if (Save()) Close();
        }
    }

    private bool Save()
    {
        var newName = (_name ?? string.Empty).Trim();
        if (newName.EndsWith(".asset")) newName = newName[..^6].Trim();

        if (string.IsNullOrEmpty(newName))
        {
            _error = "Il nome non può essere vuoto.";
            return false;
        }

        if (newName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            _error = "Il nome contiene caratteri non validi.";
            return false;
        }

        var currentPath = AssetDatabase.GetAssetPath(_asset);
        var currentName = Path.GetFileNameWithoutExtension(currentPath);

        if (newName != currentName)
        {
            var targetPath = $"{_folder}/{newName}.asset";
            if (AssetDatabase.LoadAssetAtPath<ScriptableObject>(targetPath) != null)
            {
                _error = $"Esiste già un asset in {targetPath}.";
                return false;
            }

            var renameError = AssetDatabase.RenameAsset(currentPath, newName);
            if (!string.IsNullOrEmpty(renameError))
            {
                _error = renameError;
                return false;
            }

            _name = newName;
            titleContent = new GUIContent(newName);
        }

        EditorUtility.SetDirty(_asset);
        AssetDatabase.SaveAssets();
        return true;
    }

    private void OnDestroy()
    {
        if (_editor != null) DestroyImmediate(_editor);
    }

}
