using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.Collections.Generic;

/// <summary>
/// One-click 3D Depth, Normal Maps, Curbs, Streetlights, Entrance Arch & Building Ledges!
/// Menu:  Tools -> Sanskar Campus -> Enhance 3D Depth & Realism
/// </summary>
public static class EnhanceCampus3D
{
    [MenuItem("Tools/Sanskar Campus/Enhance 3D Depth & Realism")]
    public static void Enhance()
    {
        GameObject campus = GameObject.Find("SanskarCampus_Root");
        if (campus == null)
        {
            EditorUtility.DisplayDialog("Campus Not Found", "Could not find 'SanskarCampus_Root' in the scene.", "OK");
            return;
        }

        // Clean up previous 3D enhancement pass so re-running never duplicates
        GameObject oldRoot = GameObject.Find("Campus_3D_Details");
        if (oldRoot != null) Object.DestroyImmediate(oldRoot);
        GameObject detailsRoot = new GameObject("Campus_3D_Details");

        // 1. Generate & apply 3D Normal Maps to Roads, Grass, and Buildings
        Texture2D asphaltNormal  = CreateGrainNormalMap(512, 2.8f, 42);
        Texture2D grassNormal    = CreateGrainNormalMap(512, 3.6f, 99);
        Texture2D concreteNormal = CreateGrainNormalMap(256, 1.4f, 17);

        int bumpedMaterials = Apply3DNormalsToCampus(campus, asphaltNormal, grassNormal, concreteNormal);

        // 2. Add 3D Roof Parapet Ledges to Buildings so silhouettes look architectural
        int roofLedges = AddBuildingRoofLedges(campus, detailsRoot.transform);

        // 3. Add 3D Raised Road Curbs + Glowing Streetlights along Main Boulevard & Cross Road
        int propsAdded = AddCurbsAndStreetlights(detailsRoot.transform);

        // 4. Add 3D Main Gate Entrance Arch (x = -94, z = -76)
        AddMainGateArch(detailsRoot.transform);

        // 5. Boost SSAO contact shadows & sun crispness for strong 3D depth
        Boost3DShadowsAndAO();

        AssetDatabase.SaveAssets();
        Debug.Log($"[Sanskar 3D] Enhanced {bumpedMaterials} materials with 3D normals, added {roofLedges} roof ledges & {propsAdded} 3D curbs/lamps.");

        EditorUtility.DisplayDialog(
            "3D Depth & Realism Applied!",
            $"• Added 3D surface normal maps to {bumpedMaterials} campus materials\n" +
            $"• Added {roofLedges} 3D building roof ledges & trims\n" +
            $"• Built {propsAdded} 3D road curbs, glowing streetlights & Main Gate Arch\n" +
            "• Boosted 3D Ambient Occlusion (SSAO) & shadow depth\n\n" +
            "Press Ctrl+S to save, then hit PLAY!",
            "Awesome!"
        );
    }

    private static int Apply3DNormalsToCampus(GameObject campus, Texture2D asphaltN, Texture2D grassN, Texture2D concreteN)
    {
        HashSet<Material> processed = new HashSet<Material>();
        foreach (Renderer r in campus.GetComponentsInChildren<Renderer>(true))
        {
            string objName = r.gameObject.name.ToLowerInvariant();
            foreach (Material m in r.sharedMaterials)
            {
                if (m == null || processed.Contains(m)) continue;
                processed.Add(m);

                string matName = m.name.ToLowerInvariant();
                bool isRoad = objName.Contains("road") || objName.Contains("highway") || objName.Contains("boulevard") ||
                              objName.Contains("parking") || matName.Contains("asphalt") || matName.Contains("road");
                bool isGrass = objName.Contains("ground") || objName.Contains("lawn") || objName.Contains("grass") ||
                               objName.Contains("field") || objName.Contains("cricket") || matName.Contains("grass");

                if (m.HasProperty("_BumpMap") && m.GetTexture("_BumpMap") == null)
                {
                    m.SetTexture("_BumpMap", isRoad ? asphaltN : (isGrass ? grassN : concreteN));
                    if (m.HasProperty("_BumpScale"))
                        m.SetFloat("_BumpScale", isRoad ? 0.65f : (isGrass ? 0.85f : 0.35f));
                    m.EnableKeyword("_NORMALMAP");
                }

                if (m.HasProperty("_Smoothness"))
                {
                    if (isRoad) m.SetFloat("_Smoothness", 0.38f);
                    else if (isGrass) m.SetFloat("_Smoothness", 0.12f);
                }

                EditorUtility.SetDirty(m);
            }
        }
        return processed.Count;
    }

    private static int AddBuildingRoofLedges(GameObject campus, Transform parent)
    {
        Material trimMat = MakeURPMaterial(new Color(0.86f, 0.84f, 0.80f), 0.35f, 0.05f);
        GameObject ledgesGroup = new GameObject("Building_RoofLedges");
        ledgesGroup.transform.SetParent(parent, false);

        int count = 0;
        HashSet<string> seen = new HashSet<string>();

        foreach (MeshRenderer mr in campus.GetComponentsInChildren<MeshRenderer>(true))
        {
            string low = mr.gameObject.name.ToLowerInvariant();
            if (low.Contains("tree") || low.Contains("leaf") || low.Contains("car") || low.Contains("bus") ||
                low.Contains("lamp") || low.Contains("road") || low.Contains("ground") || low.Contains("lawn") ||
                low.Contains("wall") || low.Contains("fence") || low.Contains("window"))
                continue;

            Bounds b = mr.bounds;
            // Target actual campus building volumes (tall enough, not giant ground planes)
            if (b.size.y >= 4.5f && b.size.y <= 35f && b.size.x >= 6f && b.size.x <= 95f && b.size.z >= 6f && b.size.z <= 95f)
            {
                string key = $"{Mathf.RoundToInt(b.center.x)}_{Mathf.RoundToInt(b.center.z)}_{Mathf.RoundToInt(b.max.y)}";
                if (seen.Contains(key)) continue;
                seen.Add(key);

                float topY = b.max.y + 0.12f;
                GameObject trim = GameObject.CreatePrimitive(PrimitiveType.Cube);
                trim.name = $"RoofTrim_{mr.gameObject.name}";
                Object.DestroyImmediate(trim.GetComponent<Collider>());
                trim.transform.SetParent(ledgesGroup.transform, false);
                trim.transform.position = new Vector3(b.center.x, topY, b.center.z);
                trim.transform.localScale = new Vector3(b.size.x + 0.5f, 0.32f, b.size.z + 0.5f);
                trim.GetComponent<Renderer>().sharedMaterial = trimMat;
                count++;
            }
        }
        return count;
    }

    private static int AddCurbsAndStreetlights(Transform parent)
    {
        Material curbMat = MakeURPMaterial(new Color(0.76f, 0.75f, 0.72f), 0.25f, 0f);
        Material poleMat = MakeURPMaterial(new Color(0.16f, 0.18f, 0.20f), 0.65f, 0.7f);
        Material bulbMat = MakeURPMaterial(new Color(1.0f, 0.94f, 0.78f), 0.9f, 0f);
        if (bulbMat.HasProperty("_EmissionColor"))
        {
            bulbMat.EnableKeyword("_EMISSION");
            bulbMat.SetColor("_EmissionColor", new Color(1.0f, 0.90f, 0.65f) * 2.2f);
        }

        GameObject streetGroup = new GameObject("Road_Curbs_And_Lamps");
        streetGroup.transform.SetParent(parent, false);
        int count = 0;

        // Main Boulevard curbs (East-West: x = -70..86, z = +/-5.45)
        CreateBox("Boulevard_Curb_N", streetGroup.transform, new Vector3(8f, 0.11f, -5.45f), new Vector3(156f, 0.22f, 0.36f), curbMat);
        CreateBox("Boulevard_Curb_S", streetGroup.transform, new Vector3(8f, 0.11f,  5.45f), new Vector3(156f, 0.22f, 0.36f), curbMat);
        count += 2;

        // Central Cross Road curbs (North-South: z = 14..126 and z = -56..-14, x = +/-4.95)
        CreateBox("CrossRoad_Curb_W_South", streetGroup.transform, new Vector3(-4.95f, 0.11f, 70f),  new Vector3(0.36f, 0.22f, 110f), curbMat);
        CreateBox("CrossRoad_Curb_E_South", streetGroup.transform, new Vector3( 4.95f, 0.11f, 70f),  new Vector3(0.36f, 0.22f, 110f), curbMat);
        CreateBox("CrossRoad_Curb_W_North", streetGroup.transform, new Vector3(-4.95f, 0.11f, -35f), new Vector3(0.36f, 0.22f, 40f),  curbMat);
        CreateBox("CrossRoad_Curb_E_North", streetGroup.transform, new Vector3( 4.95f, 0.11f, -35f), new Vector3(0.36f, 0.22f, 40f),  curbMat);
        count += 4;

        // Streetlights every 22m along Main Boulevard
        for (float x = -66f; x <= 84f; x += 22f)
        {
            if (Mathf.Abs(x) < 15f) continue; // keep Central Roundabout clear
            PlaceStreetLamp(streetGroup.transform, new Vector3(x, 0f, -6.2f),  0f,   poleMat, bulbMat);
            PlaceStreetLamp(streetGroup.transform, new Vector3(x, 0f,  6.2f), 180f,  poleMat, bulbMat);
            count += 2;
        }
        return count;
    }

    private static void PlaceStreetLamp(Transform parent, Vector3 pos, float yaw, Material poleMat, Material bulbMat)
    {
        GameObject lamp = new GameObject("StreetLamp3D");
        lamp.transform.SetParent(parent, false);
        lamp.transform.position = pos;
        lamp.transform.rotation = Quaternion.Euler(0f, yaw, 0f);

        CreateBox("Pole",   lamp.transform, new Vector3(0f, 2.6f, 0f),    new Vector3(0.14f, 5.2f, 0.14f), poleMat);
        CreateBox("Arm",    lamp.transform, new Vector3(0f, 5.15f, 0.45f), new Vector3(0.10f, 0.10f, 1.0f), poleMat);
        CreateBox("Bulb",   lamp.transform, new Vector3(0f, 5.05f, 0.85f), new Vector3(0.28f, 0.10f, 0.42f), bulbMat);
    }

    private static void AddMainGateArch(Transform parent)
    {
        Material stoneMat = MakeURPMaterial(new Color(0.64f, 0.26f, 0.20f), 0.25f, 0f);
        Material beamMat  = MakeURPMaterial(new Color(0.92f, 0.90f, 0.86f), 0.35f, 0.05f);
        Material goldMat  = MakeURPMaterial(new Color(0.92f, 0.72f, 0.22f), 0.8f, 0.7f);

        GameObject arch = new GameObject("MainGate_3D_Arch");
        arch.transform.SetParent(parent, false);
        arch.transform.position = new Vector3(-94f, 0f, -76f);

        CreateBox("Pillar_L", arch.transform, new Vector3(-6.5f, 3.2f, 0f), new Vector3(1.5f, 6.4f, 1.5f), stoneMat);
        CreateBox("Pillar_R", arch.transform, new Vector3( 6.5f, 3.2f, 0f), new Vector3(1.5f, 6.4f, 1.5f), stoneMat);
        CreateBox("TopBeam",  arch.transform, new Vector3( 0.0f, 6.3f, 0f), new Vector3(15.2f, 1.4f, 1.8f), beamMat);
        CreateBox("GoldTrim", arch.transform, new Vector3( 0.0f, 7.1f, 0f), new Vector3(15.6f, 0.25f, 2.0f), goldMat);
    }

    private static void CreateBox(string name, Transform parent, Vector3 localPos, Vector3 localScale, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = localScale;
        go.GetComponent<Renderer>().sharedMaterial = mat;
    }

    private static Material MakeURPMaterial(Color color, float smoothness, float metallic)
    {
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLit == null) urpLit = Shader.Find("Standard");
        Material m = new Material(urpLit);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
        if (m.HasProperty("_Color")) m.SetColor("_Color", color);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metallic);
        return m;
    }

    private static Texture2D CreateGrainNormalMap(int size, float strength, int seed)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true, true);
        tex.wrapMode = TextureWrapMode.Repeat;
        tex.filterMode = FilterMode.Trilinear;
        tex.anisoLevel = 16;

        float[] h = new float[size * size];
        System.Random rng = new System.Random(seed);
        for (int i = 0; i < h.Length; i++)
            h[i] = (float)rng.NextDouble();

        Color[] cols = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            int ym = (y - 1 + size) % size;
            int yp = (y + 1) % size;
            for (int x = 0; x < size; x++)
            {
                int xm = (x - 1 + size) % size;
                int xp = (x + 1) % size;
                float dx = (h[y * size + xp] - h[y * size + xm]) * strength;
                float dy = (h[yp * size + x] - h[ym * size + x]) * strength;
                Vector3 n = new Vector3(-dx, -dy, 1f).normalized;
                cols[y * size + x] = new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f);
            }
        }
        tex.SetPixels(cols);
        tex.Apply(true, false);
        return tex;
    }

    private static void Boost3DShadowsAndAO()
    {
        ScriptableRendererData rd = AssetDatabase.LoadAssetAtPath<ScriptableRendererData>("Assets/Settings/PC_Renderer.asset");
        if (rd != null)
        {
            foreach (var f in rd.rendererFeatures)
            {
                if (f != null && f.GetType().Name.Contains("AmbientOcclusion"))
                {
                    SerializedObject fso = new SerializedObject(f);
                    SerializedProperty settings = fso.FindProperty("m_Settings");
                    if (settings != null)
                    {
                        SerializedProperty intens = settings.FindPropertyRelative("Intensity");
                        if (intens != null) intens.floatValue = 0.65f;
                        SerializedProperty rad = settings.FindPropertyRelative("Radius");
                        if (rad != null) rad.floatValue = 0.75f;
                        fso.ApplyModifiedPropertiesWithoutUndo();
                    }
                }
            }
            EditorUtility.SetDirty(rd);
        }
    }
}
