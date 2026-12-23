using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

/// <summary>
/// One-click Real 3D Tree Placer for Sanskar Campus!
/// Menu:  Tools -> Sanskar Campus -> Place Real Oak Trees
///
/// Automatically:
///   1. Finds your imported tree prefab (e.g., Big Oak Tree FREE) anywhere in Assets/
///   2. Hides old flat leaf-card shade trees (keeps royal palms!)
///   3. Plants real 3D trees along EVERY blueprint tree belt (Central Lawn, SCAP,
///      Exhibition Ground, West Meadow, Workshop & Labs, Hostel & SCET framing)
///   4. Randomizes natural scale & rotation so every tree looks organic!
/// </summary>
public static class ReplaceCampusTrees
{
    [MenuItem("Tools/Sanskar Campus/Place Real Oak Trees")]
    public static void PlaceTrees()
    {
        // 1. Find imported Oak / Tree prefab automatically
        GameObject treePrefab = FindTreePrefab();
        if (treePrefab == null)
        {
            EditorUtility.DisplayDialog(
                "Tree Asset Not Imported Yet",
                "Please import 'Big Oak Tree FREE' into this Unity project first:\n\n" +
                "1. Window -> Package Manager\n" +
                "2. Dropdown (top-left) -> My Assets\n" +
                "3. Select 'Big Oak Tree FREE' -> Download -> Import\n\n" +
                "Then click: Tools -> Sanskar Campus -> Place Real Oak Trees!",
                "Got it"
            );
            return;
        }

        // 2. Replace any previous RealTrees group cleanly
        GameObject oldGroup = GameObject.Find("Campus_RealTrees");
        if (oldGroup != null) Object.DestroyImmediate(oldGroup);

        GameObject root = new GameObject("Campus_RealTrees");

        // 3. Optionally hide old placeholder leaf-card shade tree meshes if identifiable
        int hiddenOld = HideOldPlaceholderTrees();

        // 4. Exact blueprint tree belt coordinates (matches campusData.js 1:1!)
        List<Vector3> pts = new List<Vector3>();
        System.Action<float, float, float, float, float> line = (x1, z1, x2, z2, step) =>
        {
            float len = Mathf.Sqrt((x2 - x1) * (x2 - x1) + (z2 - z1) * (z2 - z1));
            int n = Mathf.Max(1, Mathf.FloorToInt(len / step));
            for (int i = 0; i <= n; i++)
            {
                float t = (float)i / n;
                float jx = Mathf.Sin(i * 3.1f + x1) * 1.4f;
                float jz = Mathf.Cos(i * 2.3f + z1) * 1.4f;
                pts.Add(new Vector3(Mathf.Lerp(x1, x2, t) + jx, 0f, Mathf.Lerp(z1, z2, t) + jz));
            }
        };

        // Central Lawn / Gazebo perimeter
        line(-76, -57, -12, -57, 13f);
        line(-76, -55, -76, -16, 13f);
        line(-12, -55, -12, -16, 13f);
        pts.Add(new Vector3(-56, 0, -24));
        pts.Add(new Vector3(-26, 0, -28));
        pts.Add(new Vector3(-30, 0, -46));

        // West boundary & far-west meadow
        line(-152, -74, -106, -68, 14f);
        line(-152, -74, -152, 128, 16f);
        line(-104, -56, -104, 10, 14f);

        // SCAP Quad (Architecture & Planning)
        line(11, -70, 53, -70, 13f);
        line(11, -68, 11, -18, 13f);

        // Donut Block & Exhibition / Event Ground
        line(100, -46, 150, -44, 13f);
        line(148, -42, 148, 92, 14f);
        line(102, 14, 148, 14, 13f);
        line(102, 92, 148, 92, 13f);
        line(100, 18, 100, 44, 13f);
        line(100, 66, 100, 92, 13f);

        // Workshop & Labs north cluster + SCET South & Hostel framing
        pts.Add(new Vector3(-18, 0, -94));
        pts.Add(new Vector3(6, 0, -98));
        pts.Add(new Vector3(14, 0, -84));
        pts.Add(new Vector3(28, 0, -80));
        line(10, 104, 78, 104, 15f);
        line(-88, 148, -18, 148, 15f);

        // Normalize prefab height to a natural campus shade tree (~9-12m tall)
        float targetHeight = 9.5f;
        float prefabHeight = MeasurePrefabHeight(treePrefab);
        float baseScale = prefabHeight > 0.5f ? (targetHeight / prefabHeight) : 1.0f;

        Random.InitState(42);
        int placed = 0;
        foreach (Vector3 pos in pts)
        {
            GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(treePrefab, root.transform);
            inst.transform.position = pos;
            inst.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            float s = baseScale * Random.Range(0.78f, 1.24f);
            inst.transform.localScale = Vector3.one * s;
            inst.isStatic = true;
            placed++;
        }

        // Convert any Built-In Standard materials on the imported tree to URP Lit if needed
        FixTreeMaterialsForURP(root);

        Selection.activeGameObject = root;
        EditorUtility.DisplayDialog(
            "Real Trees Added!",
            $"Placed {placed} '{treePrefab.name}' trees around your Sanskar campus!\n" +
            (hiddenOld > 0 ? $"(Hid {hiddenOld} old placeholder tree meshes.)\n\n" : "\n") +
            "Press Ctrl+S to save your scene!",
            "Nice!"
        );
    }

    private static GameObject FindTreePrefab()
    {
        string[] queries = { "oak", "tree" };
        foreach (string q in queries)
        {
            string[] guids = AssetDatabase.FindAssets($"{q} t:Prefab");
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (path.Contains("TutorialInfo") || path.Contains("Packages/")) continue;
                GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (go != null) return go;
            }
        }
        return null;
    }

    private static float MeasurePrefabHeight(GameObject prefab)
    {
        Renderer[] rs = prefab.GetComponentsInChildren<Renderer>(true);
        if (rs.Length == 0) return 10f;
        Bounds b = rs[0].bounds;
        for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
        return b.size.y;
    }

    private static int HideOldPlaceholderTrees()
    {
        GameObject campus = GameObject.Find("SanskarCampus_Root");
        if (campus == null) return 0;
        int hidden = 0;

        foreach (Renderer r in campus.GetComponentsInChildren<Renderer>(true))
        {
            string n = r.gameObject.name.ToLowerInvariant();
            if (n.Contains("leafcard") || n.Contains("shadetrunk") || n.Contains("treeshadow"))
            {
                r.gameObject.SetActive(false);
                hidden++;
                continue;
            }

            MeshFilter mf = r.GetComponent<MeshFilter>();
            if (mf == null || mf.sharedMesh == null) continue;

            Bounds mb = mf.sharedMesh.bounds;
            Vector3 s = r.transform.lossyScale;
            float sx = Mathf.Abs(mb.size.x * s.x);
            float sy = Mathf.Abs(mb.size.y * s.y);
            float sz = Mathf.Abs(mb.size.z * s.z);

            // 1. Old leaf-spray cards: 7.2 x 6.4 quad (royal palm fronds are only ~1.7m wide)
            bool isOldLeafCard = mf.sharedMesh.vertexCount <= 8 && sx > 4.5f && sy > 4.5f && sz < 0.5f;

            // 2. Old shade tree trunks: 4.1m tall cylinder (palm trunks are 8.4m tall)
            bool isOldShadeTrunk = sy > 3.6f && sy < 4.7f && sx < 1.2f && sz < 1.2f && mf.sharedMesh.vertexCount < 80;

            // 3. Old flat tree ground shadow decals
            Material mat = r.sharedMaterial;
            bool isTreeShadowDecal = sy < 0.05f && sx > 4.5f && sx < 12f && sz > 4.5f && sz < 12f &&
                                     mat != null && mat.renderQueue >= 3000;

            if (isOldLeafCard || isOldShadeTrunk || isTreeShadowDecal)
            {
                r.gameObject.SetActive(false);
                hidden++;
            }
        }
        return hidden;
    }

    [MenuItem("Tools/Sanskar Campus/Fix Pink Tree Materials")]
    public static void FixPinkMaterialsMenu()
    {
        int fixedCount = FixAllTreeAssetsForURP();
        GameObject root = GameObject.Find("Campus_RealTrees");
        if (root != null) FixTreeMaterialsForURP(root);
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Tree Materials Fixed!", $"Converted {fixedCount} tree materials to URP Lit (zero pink trees!).", "Awesome!");
    }

    private static int FixAllTreeAssetsForURP()
    {
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLit == null) return 0;

        int count = 0;
        string[] guids = AssetDatabase.FindAssets("t:Material", new[] { "Assets/ALP_Assets" });
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (ConvertMaterialToURP(m, urpLit)) count++;
        }

        // Explicit safety wire for Big Oak Tree FREE textures (in case original shader hid them)
        string texRoot = "Assets/ALP_Assets/Big Oak Tree FREE/Models/Textures/";
        WireExplicit(
            "Assets/ALP_Assets/Big Oak Tree FREE/Models/Materials/Branches001.mat",
            texRoot + "BranchesOak001.tif",
            texRoot + "BranchesOak001_N.png",
            urpLit,
            true
        );
        WireExplicit(
            "Assets/ALP_Assets/Big Oak Tree FREE/Models/Materials/BillboardBigOak01.mat",
            texRoot + "BigOakBillboard01.tif",
            null,
            urpLit,
            true
        );
        WireExplicit(
            "Assets/ALP_Assets/Big Oak Tree FREE/Models/Materials/Trunk01.mat",
            texRoot + "barkOak001.png",
            texRoot + "barkOak001_N.png",
            urpLit,
            false
        );

        return count;
    }

    private static void WireExplicit(string matPath, string albedoPath, string normalPath, Shader urpLit, bool isFoliage)
    {
        Material m = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (m == null) return;
        m.shader = urpLit;

        Texture2D albedo = AssetDatabase.LoadAssetAtPath<Texture2D>(albedoPath);
        if (albedo != null && m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", albedo);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", Color.white);

        if (!string.IsNullOrEmpty(normalPath))
        {
            Texture2D norm = AssetDatabase.LoadAssetAtPath<Texture2D>(normalPath);
            if (norm != null && m.HasProperty("_BumpMap"))
            {
                m.SetTexture("_BumpMap", norm);
                m.EnableKeyword("_NORMALMAP");
            }
        }

        if (isFoliage)
        {
            if (m.HasProperty("_AlphaClip")) m.SetFloat("_AlphaClip", 1f);
            if (m.HasProperty("_Cutoff")) m.SetFloat("_Cutoff", 0.45f);
            if (m.HasProperty("_Cull")) m.SetFloat("_Cull", 0f);
            m.EnableKeyword("_ALPHATEST_ON");
            m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.AlphaTest;
        }
        EditorUtility.SetDirty(m);
    }

    private static void FixTreeMaterialsForURP(GameObject root)
    {
        FixAllTreeAssetsForURP();
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLit == null) return;

        foreach (Renderer r in root.GetComponentsInChildren<Renderer>(true))
        {
            foreach (Material m in r.sharedMaterials)
            {
                ConvertMaterialToURP(m, urpLit);
            }
        }
    }

    private static bool ConvertMaterialToURP(Material m, Shader urpLit)
    {
        if (m == null || m.shader == null) return false;
        if (m.shader.name == "Universal Render Pipeline/Lit") return false;

        // Grab albedo & normal textures from any common custom shader property name BEFORE switching shader
        Texture albedo = FindFirstTex(m, new[] { "_BaseMap", "_MainTex", "_Albedo", "_ColorMap", "_Diffuse" });
        Texture normal = FindFirstTex(m, new[] { "_BumpMap", "_NormalMap", "_Normal" });

        // Fallback: pick first 2D texture on the material if property name was non-standard
        if (albedo == null)
        {
            foreach (string prop in m.GetTexturePropertyNames())
            {
                if (prop.ToLowerInvariant().Contains("norm") || prop.ToLowerInvariant().Contains("bump") || prop.ToLowerInvariant().Contains("ao") || prop.ToLowerInvariant().Contains("smooth"))
                    continue;
                Texture t = m.GetTexture(prop);
                if (t != null) { albedo = t; break; }
            }
        }

        Color col = m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") :
                    m.HasProperty("_Color") ? m.GetColor("_Color") : Color.white;
        if (col.r + col.g + col.b < 0.05f) col = Color.white;

        bool isFoliage = m.name.ToLowerInvariant().Contains("branch") ||
                         m.name.ToLowerInvariant().Contains("leaf") ||
                         m.name.ToLowerInvariant().Contains("billboard");

        m.shader = urpLit;
        if (albedo != null && m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", albedo);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", col);
        if (normal != null && m.HasProperty("_BumpMap"))
        {
            m.SetTexture("_BumpMap", normal);
            m.EnableKeyword("_NORMALMAP");
        }
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", isFoliage ? 0.18f : 0.12f);

        if (isFoliage)
        {
            if (m.HasProperty("_AlphaClip")) m.SetFloat("_AlphaClip", 1f);
            if (m.HasProperty("_Cutoff")) m.SetFloat("_Cutoff", 0.42f);
            if (m.HasProperty("_Cull")) m.SetFloat("_Cull", 0f); // Double-sided leaves!
            m.EnableKeyword("_ALPHATEST_ON");
            m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.AlphaTest;
        }

        EditorUtility.SetDirty(m);
        return true;
    }

    private static Texture FindFirstTex(Material m, string[] props)
    {
        foreach (string p in props)
        {
            if (m.HasProperty(p))
            {
                Texture t = m.GetTexture(p);
                if (t != null) return t;
            }
        }
        return null;
    }
}
