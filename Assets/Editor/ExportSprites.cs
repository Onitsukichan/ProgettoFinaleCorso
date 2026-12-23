using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class ExportSprites
{
    [MenuItem("Tools/ElderSign/Export Sprites as PNG")]
    static void Export()
    {
        var paths = Selection.objects
            .Select(AssetDatabase.GetAssetPath)
            .Where(p => !string.IsNullOrEmpty(p))
            .Distinct()
            .ToArray();

        if (paths.Length == 0)
        {
            Debug.LogError("Seleziona un asset in Project.");
            return;
        }

        string folder = Path.Combine(Application.dataPath, "..", "ExportedFaces");
        Directory.CreateDirectory(folder);
        int count = 0;

        foreach (string path in paths)
        {
            var sprites = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToArray();
            if (sprites.Length == 0)
            {
                Debug.LogWarning($"{path}: nessuno sprite trovato. Controlla che Texture Type sia 'Sprite (2D and UI)'.");
                continue;
            }

            foreach (var sprite in sprites)
            {
                var tex = sprite.texture;
                Rect r = sprite.rect;

                try
                {
                    var pixels = tex.GetPixels((int)r.x, (int)r.y, (int)r.width, (int)r.height);
                    var outTex = new Texture2D((int)r.width, (int)r.height, TextureFormat.RGBA32, false);
                    outTex.SetPixels(pixels);
                    outTex.Apply();

                    File.WriteAllBytes(Path.Combine(folder, sprite.name + ".png"), outTex.EncodeToPNG());
                    Object.DestroyImmediate(outTex);
                    count++;
                }
                catch (UnityException e)
                {
                    Debug.LogError($"{sprite.name}: {e.Message} — attiva Read/Write Enabled sull'immagine sorgente.");
                }
            }
        }

        AssetDatabase.Refresh();
        Debug.Log($"Esportati {count} sprite in {folder}");
    }
}