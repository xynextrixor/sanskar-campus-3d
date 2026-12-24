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
    public static void Enhance()
    {
        GameObject campus = GameObject.Find("SanskarCampus_Root");
        if (campus == null)
        {
            SetupWholeGame.ShowDialog("Campus Not Found", "Could not find 'SanskarCampus_Root' in the scene.", "OK");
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

        // 1b. Hide old GLB highway/median/ground-road meshes so they never cross our Unity NH-24 highway!
        HideOldGLBHighwayAndRoads(campus);

        // 2. Build solid URP Grass Ground + Asphalt Roads + Parking Lots + Dashed Lines
        int groundRoadsAdded = BuildUnityGroundAndRoads(detailsRoot.transform, grassNormal, asphaltNormal);

        // 3. Add 3D Raised Road Curbs + Glowing Streetlights along Main Boulevard & Cross Road
        int propsAdded = AddCurbsAndStreetlights(detailsRoot.transform);

        // 4. Boost SSAO contact shadows & sun crispness for strong 3D depth
        Boost3DShadowsAndAO();

        AssetDatabase.SaveAssets();
        Debug.Log($"[Sanskar 3D] Built {groundRoadsAdded} ground/road meshes, enhanced {bumpedMaterials} materials, added {propsAdded} curbs/lamps.");

        SetupWholeGame.ShowDialog(
            "3D Depth & Realism Applied!",
            $"• Added 3D surface normal maps to {bumpedMaterials} campus materials\n" +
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
                    if (isRoad) m.SetFloat("_Smoothness", 0.12f);
                    else if (isGrass) m.SetFloat("_Smoothness", 0.05f);
                }
                if (m.HasProperty("_Metallic") && (isRoad || isGrass))
                {
                    m.SetFloat("_Metallic", 0f);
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

    private static int BuildUnityGroundAndRoads(Transform parent, Texture2D grassNormal, Texture2D asphaltNormal)
    {
        GameObject grRoot = new GameObject("Campus_Ground_And_Roads_3D");
        grRoot.transform.SetParent(parent, false);
        int count = 0;

        // Lush Grass Ground Texture + Material (prefer GrassFlowersFREE Ground/Grass01_BigUV.png!)
        Texture2D grassTex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/ALP_Assets/GrassFlowersFREE/Textures/Ground/Grass01_BigUV.png");
        bool usingALP = grassTex != null;
        if (!usingALP) grassTex = CreateGrassAlbedoTexture(512);
        else
        {
            grassTex.filterMode = FilterMode.Trilinear;
            grassTex.anisoLevel = 16;
        }
        Material grassMat = MakeURPMaterial(Color.white, 0.06f, 0f);
        if (grassMat.HasProperty("_BaseMap"))
        {
            grassMat.SetTexture("_BaseMap", grassTex);
            grassMat.SetTextureScale("_BaseMap", usingALP ? new Vector2(85f, 85f) : new Vector2(45f, 45f));
        }
        if (grassMat.HasProperty("_BumpMap"))
        {
            grassMat.SetTexture("_BumpMap", grassNormal);
            grassMat.SetFloat("_BumpScale", 0.7f);
            grassMat.EnableKeyword("_NORMALMAP");
        }

        // Asphalt Road Texture + Material
        Texture2D roadTex = CreateAsphaltAlbedoTexture(256);
        Material roadMat = MakeURPMaterial(Color.white, 0.14f, 0f);
        if (roadMat.HasProperty("_BaseMap"))
        {
            roadMat.SetTexture("_BaseMap", roadTex);
            roadMat.SetTextureScale("_BaseMap", new Vector2(18f, 4f));
        }
        if (roadMat.HasProperty("_BumpMap"))
        {
            roadMat.SetTexture("_BumpMap", asphaltNormal);
            roadMat.SetFloat("_BumpScale", 0.55f);
            roadMat.EnableKeyword("_NORMALMAP");
        }

        Material lineMat = MakeURPMaterial(new Color(0.94f, 0.94f, 0.92f), 0.2f, 0f);

        // 1. Whole Campus Grass Ground Plane (top at y = 0.0)
        GameObject ground = CreateNoColBox("Whole_Campus_GrassGround", grRoot.transform, new Vector3(0f, -0.05f, 15f), new Vector3(650f, 0.10f, 650f), grassMat);
        count++;

        // 2. Main Boulevard (x: -84..102, z: 0, width: 10.5m)
        CreateRoadSegment("Road_MainBoulevard", grRoot.transform, new Vector3(9f, 0.012f, 0f), new Vector3(186f, 0.024f, 10.5f), 0f, roadMat, lineMat, true);
        count++;

        // 3. Central Cross Road (x: 0, z: -64..136, width: 9.5m)
        CreateRoadSegment("Road_CentralCross", grRoot.transform, new Vector3(0f, 0.013f, 36f), new Vector3(200f, 0.024f, 9.5f), 90f, roadMat, lineMat, true);
        count++;

        // 4. West Spine Road (x: -96, z: -62..148, width: 9.0m)
        CreateRoadSegment("Road_WestSpine", grRoot.transform, new Vector3(-96f, 0.012f, 43f), new Vector3(210f, 0.024f, 9.0f), 90f, roadMat, lineMat, true);
        count++;

        // 5. East Outer Road (x: 92, z: -72..102, width: 8.5m)
        CreateRoadSegment("Road_EastOuter", grRoot.transform, new Vector3(92f, 0.012f, 15f), new Vector3(174f, 0.024f, 8.5f), 90f, roadMat, lineMat, true);
        count++;

        // 6. Main Gate Approach Road (x: -90, z: -76..-10, width: 11m)
        CreateRoadSegment("Road_MainGateApproach", grRoot.transform, new Vector3(-90f, 0.013f, -43f), new Vector3(66f, 0.024f, 11f), 90f, roadMat, lineMat, true);
        count++;

        // 7. North Perimeter Road along north edge of Central Lawn & SCAP Quad (z = -60, x = -88..92)
        CreateRoadSegment("Road_NorthPerimeter", grRoot.transform, new Vector3(2f, 0.012f, -60f), new Vector3(180f, 0.024f, 8.0f), 0f, roadMat, lineMat, true);
        count++;

        // 8. N.H. 24 Highway (+0.24 rad in Unity Y-up tilts +X toward -Z, matching blueprint!)
        CreateRoadSegment("Road_NH24_Highway", grRoot.transform, new Vector3(-94f, 0.014f, -96f), new Vector3(520f, 0.026f, 24f), +0.24f * Mathf.Rad2Deg, roadMat, lineMat, true);
        count++;

        // 9. Roundabout 1 (-84, 0) and Roundabout 2 (0, 0) green islands
        CreateRoundaboutIsland("Roundabout_1_Island", grRoot.transform, new Vector3(-84f, 0.026f, 0f), 5.4f, grassMat);
        CreateRoundaboutIsland("Roundabout_2_Island", grRoot.transform, new Vector3(  0f, 0.026f, 0f), 5.8f, grassMat);
        count += 2;

        // 8. All 6 Parking Lots
        CreateNoColBox("Parking_MainGate",  grRoot.transform, new Vector3(-94f, 0.011f, -64f), new Vector3(24f, 0.022f, 18f), roadMat);
        CreateNoColBox("Parking_North",     grRoot.transform, new Vector3(-64f, 0.011f, -72f), new Vector3(22f, 0.022f, 10f), roadMat);
        CreateNoColBox("Parking_Pharmacy",  grRoot.transform, new Vector3( 64f, 0.011f, -10f), new Vector3(26f, 0.022f, 10f), roadMat);
        CreateNoColBox("Parking_SCET_East", grRoot.transform, new Vector3( 80f, 0.011f,  50f), new Vector3(11f, 0.022f, 68f), roadMat);
        CreateNoColBox("Parking_NE_Donut",  grRoot.transform, new Vector3(124f, 0.011f, -56f), new Vector3(42f, 0.022f, 14f), roadMat);
        CreateNoColBox("Parking_WestBldg",  grRoot.transform, new Vector3(-116f, 0.011f, 16f), new Vector3(20f, 0.022f, 10f), roadMat);
        count += 6;

        return count;
    }

    private static void CreateRoadSegment(string name, Transform parent, Vector3 pos, Vector3 scale, float yawDeg, Material roadMat, Material lineMat, bool dashedCenter)
    {
        GameObject seg = new GameObject(name);
        seg.transform.SetParent(parent, false);
        seg.transform.position = pos;
        seg.transform.rotation = Quaternion.Euler(0f, yawDeg, 0f);

        CreateNoColBox("Asphalt", seg.transform, Vector3.zero, scale, roadMat);

        if (dashedCenter)
        {
            float len = scale.x;
            for (float d = -len * 0.48f; d <= len * 0.48f; d += 7f)
            {
                CreateNoColBox("Dash", seg.transform, new Vector3(d, scale.y * 0.52f, 0f), new Vector3(3.2f, 0.008f, 0.22f), lineMat);
            }
        }
    }

    private static GameObject CreateNoColBox(string name, Transform parent, Vector3 localPos, Vector3 localScale, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        Collider c = go.GetComponent<Collider>();
        if (c != null) Object.DestroyImmediate(c);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = localScale;
        Renderer r = go.GetComponent<Renderer>();
        if (r != null)
        {
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = true;
        }
        return go;
    }

    private static void HideOldGLBHighwayAndRoads(GameObject campus)
    {
        foreach (Transform t in campus.GetComponentsInChildren<Transform>(true))
        {
            string low = t.name.ToLowerInvariant();
            if (low.Contains("ground-and-roads") || low.Contains("highway") || low.Contains("median") || low.Contains("road"))
            {
                foreach (Renderer r in t.GetComponentsInChildren<Renderer>(true))
                    r.enabled = false;
            }
        }
        // Also hide any leftover static GLB cars/buses sitting out on the old highway (z < -85)
        foreach (Renderer r in campus.GetComponentsInChildren<Renderer>(true))
        {
            if (r.bounds.center.z < -82f && r.bounds.size.y < 3.5f && r.bounds.size.x < 12f)
                r.enabled = false;
        }
    }

    private static void CreateRoundaboutIsland(string name, Transform parent, Vector3 pos, float radius, Material mat)
    {
        GameObject cyl = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cyl.name = name;
        Collider c = cyl.GetComponent<Collider>();
        if (c != null) Object.DestroyImmediate(c);
        cyl.transform.SetParent(parent, false);
        cyl.transform.position = pos;
        cyl.transform.localScale = new Vector3(radius * 2f, 0.05f, radius * 2f);
        Renderer r = cyl.GetComponent<Renderer>();
        if (r != null) r.sharedMaterial = mat;
    }

    private static Texture2D CreateGrassAlbedoTexture(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
        tex.wrapMode = TextureWrapMode.Repeat;
        tex.filterMode = FilterMode.Trilinear;
        tex.anisoLevel = 16;
        System.Random rng = new System.Random(101);
        Color[] px = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float n = (float)rng.NextDouble();
                float patch = Mathf.PerlinNoise(x * 0.03f, y * 0.03f);
                float g = Mathf.Lerp(0.36f, 0.56f, patch * 0.7f + n * 0.3f);
                float r = g * 0.46f;
                float b = g * 0.26f;
                px[y * size + x] = new Color(r, g, b, 1f);
            }
        }
        tex.SetPixels(px);
        tex.Apply(true, false);
        return tex;
    }

    private static Texture2D CreateAsphaltAlbedoTexture(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
        tex.wrapMode = TextureWrapMode.Repeat;
        tex.filterMode = FilterMode.Trilinear;
        tex.anisoLevel = 16;
        System.Random rng = new System.Random(202);
        Color[] px = new Color[size * size];
        for (int i = 0; i < px.Length; i++)
        {
            float v = 0.20f + (float)rng.NextDouble() * 0.06f;
            px[i] = new Color(v, v, v + 0.01f, 1f);
        }
        tex.SetPixels(px);
        tex.Apply(true, false);
        return tex;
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
