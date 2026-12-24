using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

/// <summary>
/// One-click 3D Grass Clumps across Sanskar Campus Lawns & Grounds!
/// Menu:  Tools -> Sanskar Campus -> Add 3D Grass on Lawns
/// </summary>
public static class SetupCampusGrass
{
    [MenuItem("Tools/Sanskar Campus/Add Heavy Grass Across Whole Grassland")]
    public static void AddGrass()
    {
        GameObject oldRoot = GameObject.Find("Campus_3D_Grass");
        if (oldRoot != null) Object.DestroyImmediate(oldRoot);
        GameObject grassRoot = new GameObject("Campus_3D_Grass");

        List<GameObject> importedGrass = FindImportedGrassPrefabs();
        bool useImported = importedGrass.Count > 0;

        Mesh sharedMesh = useImported ? null : CreateCrossedGrassMesh();
        List<Material> grassMats = useImported ? null : CreateGrassURPMaterials();

        System.Random rng = new System.Random(2026);
        int count = 0;

        bool NotOnRoad(Vector3 pos) =>
            Mathf.Abs(pos.x) > 8.5f &&
            Mathf.Abs(pos.z) > 8.5f &&
            Mathf.Abs(pos.x + 96f) > 7.5f &&
            Mathf.Abs(pos.x - 92f) > 7.5f &&
            pos.z > -74f;

        // 1. Central Lawn (around Gazebo at -44, -36)
        count += ScatterZone(grassRoot.transform, "CentralLawn", -86f, -10f, -68f, -10f, 1200,
            pos => NotOnRoad(pos) && Vector2.Distance(new Vector2(pos.x, pos.z), new Vector2(-44f, -36f)) > 7.5f,
            importedGrass, sharedMesh, grassMats, rng);

        // 2. Sports / Cricket Ground outer grass
        count += ScatterZone(grassRoot.transform, "SportsGround", -86f, -10f, 10f, 92f, 1200,
            pos => NotOnRoad(pos) && Vector2.Distance(new Vector2(pos.x, pos.z), new Vector2(-48f, 52f)) > 11f,
            importedGrass, sharedMesh, grassMats, rng);

        // 3. SCAP Landscaped Quad
        count += ScatterZone(grassRoot.transform, "SCAPQuad", 10f, 82f, -68f, -10f, 900,
            NotOnRoad, importedGrass, sharedMesh, grassMats, rng);

        // 4. North & East Outer Green Belts
        count += ScatterZone(grassRoot.transform, "NorthEastBelt", 10f, 145f, 10f, 115f, 1000,
            pos => NotOnRoad(pos) && Mathf.Abs(pos.x - 80f) > 7f,
            importedGrass, sharedMesh, grassMats, rng);

        // 5. West Outer Grassland (left of West Spine Road)
        count += ScatterZone(grassRoot.transform, "WestOuterGrass", -155f, -106f, -72f, 130f, 800,
            NotOnRoad, importedGrass, sharedMesh, grassMats, rng);

        // 6. South-East Exhibition & Pharmacy Grassland
        count += ScatterZone(grassRoot.transform, "SouthEastGrass", 100f, 155f, -72f, 90f, 900,
            NotOnRoad, importedGrass, sharedMesh, grassMats, rng);

        // 7. Front Gate Green Strips (North of Service Road, avoiding Gate Apron)
        count += ScatterZone(grassRoot.transform, "FrontGateLawns", -155f, 155f, -86f, -72f, 400,
            pos => Mathf.Abs(pos.x + 74f) > 22f,
            importedGrass, sharedMesh, grassMats, rng);

        SetupWholeGame.ShowDialog(
            "Heavy Grass Added!",
            $"Scattered {count} lush 3D grass clumps across the whole campus grassland" +
            (useImported ? " using your Grass Asset!" : "!") +
            "\n\nPress Ctrl+S to save, then hit PLAY!",
            "Awesome!"
        );
    }

    private static int ScatterZone(
        Transform parent,
        string zoneName,
        float minX, float maxX, float minZ, float maxZ,
        int targetCount,
        System.Predicate<Vector3> allowPos,
        List<GameObject> importedPrefabs,
        Mesh sharedMesh,
        List<Material> grassMats,
        System.Random rng)
    {
        GameObject zoneObj = new GameObject(zoneName);
        zoneObj.transform.SetParent(parent, false);

        int placed = 0;
        int attempts = 0;
        while (placed < targetCount && attempts < targetCount * 4)
        {
            attempts++;
            float x = Mathf.Lerp(minX, maxX, (float)rng.NextDouble());
            float z = Mathf.Lerp(minZ, maxZ, (float)rng.NextDouble());
            Vector3 pos = new Vector3(x, 0.01f, z);
            if (!allowPos(pos)) continue;

            float yaw = (float)rng.NextDouble() * 360f;
            float scale = 0.95f + (float)rng.NextDouble() * 0.90f;

            if (importedPrefabs.Count > 0)
            {
                GameObject p = importedPrefabs[placed % importedPrefabs.Count];
                GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(p, zoneObj.transform);
                inst.transform.position = pos;
                inst.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
                inst.transform.localScale *= scale;
            }
            else
            {
                GameObject tuft = new GameObject($"Grass_{placed + 1:000}");
                tuft.transform.SetParent(zoneObj.transform, false);
                tuft.transform.position = pos;
                tuft.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
                tuft.transform.localScale = new Vector3(scale, scale * (0.85f + (float)rng.NextDouble() * 0.4f), scale);

                MeshFilter mf = tuft.AddComponent<MeshFilter>();
                mf.sharedMesh = sharedMesh;
                MeshRenderer mr = tuft.AddComponent<MeshRenderer>();
                mr.sharedMaterial = grassMats[placed % grassMats.Count];
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            placed++;
        }
        return placed;
    }

    private static Mesh CreateCrossedGrassMesh()
    {
        Mesh m = new Mesh { name = "CampusGrassTuftMesh" };
        List<Vector3> verts = new List<Vector3>();
        List<Vector2> uvs = new List<Vector2>();
        List<int> tris = new List<int>();

        float[] angles = { 0f, 60f, 120f };
        float w = 0.55f;
        float h = 0.52f;

        for (int i = 0; i < angles.Length; i++)
        {
            Quaternion rot = Quaternion.Euler(0f, angles[i], 0f);
            Vector3 r = rot * Vector3.right * w;
            int idx = verts.Count;

            verts.Add(-r);
            verts.Add(r);
            verts.Add(r + Vector3.up * h);
            verts.Add(-r + Vector3.up * h);

            uvs.Add(new Vector2(0f, 0f));
            uvs.Add(new Vector2(1f, 0f));
            uvs.Add(new Vector2(1f, 1f));
            uvs.Add(new Vector2(0f, 1f));

            tris.Add(idx + 0); tris.Add(idx + 2); tris.Add(idx + 1);
            tris.Add(idx + 0); tris.Add(idx + 3); tris.Add(idx + 2);
        }

        m.SetVertices(verts);
        m.SetUVs(0, uvs);
        m.SetTriangles(tris, 0);
        m.RecalculateNormals();
        m.RecalculateBounds();
        return m;
    }

    private static List<Material> CreateGrassURPMaterials()
    {
        var mats = new List<Material>();
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLit == null) urpLit = Shader.Find("Standard");

        // Load real HD Grass & Flower textures from GrassFlowersFREE if present!
        string[] paths =
        {
            "Assets/ALP_Assets/GrassFlowersFREE/Textures/GrassFlowers/grass01.tga",
            "Assets/ALP_Assets/GrassFlowersFREE/Textures/GrassFlowers/grass02.tga",
            "Assets/ALP_Assets/GrassFlowersFREE/Textures/GrassFlowers/grassFlower01.tga",
            "Assets/ALP_Assets/GrassFlowersFREE/Textures/GrassFlowers/grassFlower02.tga",
            "Assets/ALP_Assets/GrassFlowersFREE/Textures/GrassFlowers/grassFlower03.tga",
            "Assets/ALP_Assets/GrassFlowersFREE/Textures/GrassFlowers/grassFlower05.tga",
        };

        foreach (string p in paths)
        {
            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(p);
            if (tex != null)
            {
                tex.wrapMode = TextureWrapMode.Clamp;
                tex.filterMode = FilterMode.Trilinear;
                tex.anisoLevel = 8;
                mats.Add(BuildAlphaCutoutGrassMat(urpLit, tex));
            }
        }

        if (mats.Count == 0)
            mats.Add(BuildAlphaCutoutGrassMat(urpLit, CreateFallbackGrassTexture()));

        return mats;
    }

    private static Material BuildAlphaCutoutGrassMat(Shader urpLit, Texture2D tex)
    {
        Material m = new Material(urpLit);
        if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", tex);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", Color.white);
        if (m.HasProperty("_AlphaClip")) m.SetFloat("_AlphaClip", 1f);
        if (m.HasProperty("_Cutoff")) m.SetFloat("_Cutoff", 0.35f);
        if (m.HasProperty("_Cull")) m.SetFloat("_Cull", 0f);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.12f);
        m.EnableKeyword("_ALPHATEST_ON");
        m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.AlphaTest;
        return m;
    }

    private static Texture2D CreateFallbackGrassTexture()
    {
        int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        Color[] px = new Color[size * size];
        for (int i = 0; i < px.Length; i++) px[i] = new Color(0.18f, 0.45f, 0.14f, 0f);

        System.Random rng = new System.Random(77);
        for (int b = 0; b < 11; b++)
        {
            float baseX = 12f + b * 10.2f + (float)(rng.NextDouble() * 4f - 2f);
            float tipX = baseX + (float)(rng.NextDouble() * 22f - 11f);
            float bladeH = size * (0.58f + (float)rng.NextDouble() * 0.36f);
            float baseW = 5.5f;

            for (int y = 0; y < (int)bladeH; y++)
            {
                float t = y / bladeH;
                float cx = Mathf.Lerp(baseX, tipX, t * t);
                float halfW = baseW * (1f - t * 0.92f);
                Color col = Color.Lerp(new Color(0.16f, 0.38f, 0.12f, 1f), new Color(0.42f, 0.68f, 0.24f, 1f), t);

                for (int x = Mathf.Max(0, Mathf.FloorToInt(cx - halfW)); x <= Mathf.Min(size - 1, Mathf.CeilToInt(cx + halfW)); x++)
                    px[y * size + x] = col;
            }
        }
        tex.SetPixels(px);
        tex.Apply(true, false);
        return tex;
    }

    private static List<GameObject> FindImportedGrassPrefabs()
    {
        var list = new List<GameObject>();
        string[] guids = AssetDatabase.FindAssets("t:Prefab");
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            string low = path.ToLowerInvariant();
            if (low.Contains("tutorialinfo") || low.Contains("packages/") || low.Contains("models/sanskar") || low.Contains("survivalist"))
                continue;
            if (low.Contains("grass") || low.Contains("flower") || low.Contains("fern") || low.Contains("weed"))
            {
                GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (go != null && go.GetComponentInChildren<Renderer>(true) != null)
                {
                    if (urpLit != null)
                    {
                        foreach (Renderer r in go.GetComponentsInChildren<Renderer>(true))
                        {
                            foreach (Material m in r.sharedMaterials)
                            {
                                if (m != null && m.shader != null && !m.shader.name.StartsWith("Universal Render Pipeline/"))
                                {
                                    Texture mainTex = m.HasProperty("_MainTex") ? m.GetTexture("_MainTex") : null;
                                    Color col = m.HasProperty("_Color") ? m.GetColor("_Color") : Color.white;
                                    m.shader = urpLit;
                                    if (mainTex != null && m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", mainTex);
                                    if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", col);
                                    if (m.HasProperty("_AlphaClip")) m.SetFloat("_AlphaClip", 1f);
                                    if (m.HasProperty("_Cutoff")) m.SetFloat("_Cutoff", 0.35f);
                                    if (m.HasProperty("_Cull")) m.SetFloat("_Cull", 0f);
                                    m.EnableKeyword("_ALPHATEST_ON");
                                    EditorUtility.SetDirty(m);
                                }
                            }
                        }
                    }
                    list.Add(go);
                }
            }
        }
        return list;
    }
}
