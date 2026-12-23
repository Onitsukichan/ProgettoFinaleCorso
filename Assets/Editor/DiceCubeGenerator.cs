using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class DiceCubeGenerator
{
    // Ordine delle facce: +X, -X, +Y, -Y, +Z, -Z
    // Corrisponde all'ordine delle sottomesh del mesh
    [MenuItem("Tools/ElderSign/Generate Dice Cube")]
    static void Generate()
    {
        var mesh = BuildCube();
        string meshPath = "Assets/Art/Dice/DiceCube.asset";
        Directory.CreateDirectory("Assets/Art/Dice");

        AssetDatabase.CreateAsset(mesh, AssetDatabase.GenerateUniqueAssetPath(meshPath));
        AssetDatabase.SaveAssets();

        // Prefab con Rigidbody e collider
        var go = new GameObject("DiceCube");
        var filter = go.AddComponent<MeshFilter>();
        filter.sharedMesh = mesh;

        var renderer = go.AddComponent<MeshRenderer>();
        renderer.sharedMaterials = new Material[6];

        var col = go.AddComponent<BoxCollider>();
        col.size = Vector3.one;

        var rb = go.AddComponent<Rigidbody>();
        rb.mass = 1f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        string prefabPath = AssetDatabase.GenerateUniqueAssetPath("Assets/Prefabs/DiceCube.prefab");
        Directory.CreateDirectory("Assets/Prefabs");
        PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
        Object.DestroyImmediate(go);

        Debug.Log($"Mesh: {meshPath} — Prefab: {prefabPath}. Assegna i 6 materiali al prefab.");
        Selection.activeObject = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
    }

    static Mesh BuildCube()
    {
        // Un cubo di lato 1 centrato nell'origine.
        // Ogni faccia = 4 vertici, 2 triangoli, UV 0..1 (la texture della faccia la assegni per materiale).
        Vector3[] normals =
        {
            Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back
        };

        var verts = new System.Collections.Generic.List<Vector3>();
        var norms = new System.Collections.Generic.List<Vector3>();
        var uvs = new System.Collections.Generic.List<Vector2>();
        var tris = new System.Collections.Generic.List<int>();
        var submeshTris = new System.Collections.Generic.List<int[]>();

        for (int f = 0; f < 6; f++)
        {
            Vector3 n = normals[f];
            Vector3 up = Mathf.Abs(n.y) > 0.5f ? Vector3.forward : Vector3.up;
            Vector3 right = Vector3.Cross(up, n).normalized;
            up = Vector3.Cross(n, right).normalized;

            Vector3 center = n * 0.5f;
            Vector3 a = center - right * 0.5f - up * 0.5f;
            Vector3 b = center + right * 0.5f - up * 0.5f;
            Vector3 c = center + right * 0.5f + up * 0.5f;
            Vector3 d = center - right * 0.5f + up * 0.5f;

            int baseIndex = verts.Count;
            verts.Add(a); verts.Add(b); verts.Add(c); verts.Add(d);
            for (int i = 0; i < 4; i++) norms.Add(n);

            // UV: la texture della faccia occupa tutto 0..1
            uvs.Add(new Vector2(0, 0));
            uvs.Add(new Vector2(1, 0));
            uvs.Add(new Vector2(1, 1));
            uvs.Add(new Vector2(0, 1));

            // Winding orario visto da fuori
            int[] faceTris = { baseIndex, baseIndex + 1, baseIndex + 2, baseIndex, baseIndex + 2, baseIndex + 3 };
            submeshTris.Add(faceTris);
        }

        var mesh = new Mesh { name = "DiceCube" };
        mesh.SetVertices(verts);
        mesh.SetNormals(norms);
        mesh.SetUVs(0, uvs);
        mesh.subMeshCount = 6;

        for (int i = 0; i < 6; i++)
            mesh.SetTriangles(submeshTris[i], i);

        mesh.RecalculateBounds();
        mesh.RecalculateTangents();
        return mesh;
    }
}
