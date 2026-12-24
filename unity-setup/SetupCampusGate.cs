using UnityEngine;
using UnityEditor;

/// <summary>
/// Builds the real Sanskar Educational Group Entry Gate matching the Google Street View photo:
/// - Twin cream stone pillars with 3 recessed cutout niches + stepped plinths
/// - Maroon angled overhang arch with crisp 'SANSKAR Educational Group' signage
/// - Deep-blue Courses Banner Wall (B.TECH | B.PHARM | BBA | BCA | ...)
/// - Two tall N.H. 24 Highway Billboards on steel poles
/// - Black-and-white painted highway curb + brick boundary walls + iron grill fence + guard booth
/// </summary>
public static class SetupCampusGate
{
    public static void Setup()
    {
        GameObject oldGate = GameObject.Find("Sanskar_Real_EntryGate");
        if (oldGate != null) Object.DestroyImmediate(oldGate);

        // Hide the old GLB gate meshes near (-94, -76) so only the new real gate appears!
        GameObject campus = GameObject.Find("SanskarCampus_Root");
        if (campus != null)
        {
            foreach (Renderer r in campus.GetComponentsInChildren<Renderer>(true))
            {
                string low = r.gameObject.name.ToLowerInvariant();
                Vector3 c = r.bounds.center;
                float distToGate = Vector2.Distance(new Vector2(c.x, c.z), new Vector2(-94f, -76f));
                if (low.Contains("gate") || (distToGate < 14f && r.bounds.size.y > 1.5f && r.bounds.size.x < 30f))
                {
                    r.gameObject.SetActive(false);
                }
            }
        }

        GameObject root = new GameObject("Sanskar_Real_EntryGate");
        root.transform.position = new Vector3(-94f, 0f, -76f);

        Material creamStone = MakeURP(new Color(0.89f, 0.86f, 0.79f), 0.22f, 0f);
        Material plinthMat  = MakeURP(new Color(0.45f, 0.42f, 0.39f), 0.20f, 0f);
        Material maroonMat  = MakeURP(new Color(0.48f, 0.14f, 0.13f), 0.32f, 0.05f);
        Material darkNiche  = MakeURP(new Color(0.14f, 0.12f, 0.12f), 0.25f, 0.2f);
        Material brickMat   = MakeURP(new Color(0.56f, 0.25f, 0.18f), 0.18f, 0f);
        Material ironMat    = MakeURP(new Color(0.12f, 0.13f, 0.15f), 0.55f, 0.7f);
        Material blueBanner = MakeURP(new Color(0.08f, 0.18f, 0.46f), 0.25f, 0f);
        Material boardWhite = MakeURP(new Color(0.95f, 0.96f, 0.97f), 0.30f, 0f);
        Material glassMat   = MakeURP(new Color(0.15f, 0.24f, 0.32f), 0.85f, 0.1f);
        Material curbWhite  = MakeURP(new Color(0.92f, 0.92f, 0.90f), 0.18f, 0f);
        Material curbBlack  = MakeURP(new Color(0.12f, 0.12f, 0.13f), 0.18f, 0f);

        // Load real cropped photo textures if present!
        Material archPhotoMat  = LoadPhotoSignMat("Assets/Textures/Gate_Arch_Sign.png");
        Material bannerPhotoMat= LoadPhotoSignMat("Assets/Textures/Gate_Courses_Banner.png");
        Material bbPhotoMat    = LoadPhotoSignMat("Assets/Textures/Gate_Billboard_Sanskar.png");

        // 1. Twin Stepped Cream Pillars with 3 Recessed Cutout Niches each
        BuildGatePillar("Gate_Pillar_Left",  root.transform, new Vector3(-6.8f, 0f, 0f), creamStone, plinthMat, darkNiche, maroonMat);
        BuildGatePillar("Gate_Pillar_Right", root.transform, new Vector3( 6.8f, 0f, 0f), creamStone, plinthMat, darkNiche, maroonMat);

        // 2. Maroon Overhang Arch Canopy + Real Photo Signboard ('SANSKAR Educational Group')
        GameObject beam = new GameObject("Gate_Arch_Canopy");
        beam.transform.SetParent(root.transform, false);
        CreateBox("MainBeam",   beam.transform, new Vector3(0f, 6.75f, 0f),   new Vector3(16.4f, 1.35f, 1.9f), maroonMat, true);
        CreateBox("UpperCap",   beam.transform, new Vector3(0.4f, 7.52f, 0f), new Vector3(17.4f, 0.26f, 2.25f), maroonMat, false);
        CreateBox("LowerTrim",  beam.transform, new Vector3(0f, 6.02f, 0f),   new Vector3(15.6f, 0.16f, 2.05f), creamStone, false);
        CreateBox("RightWing",  beam.transform, new Vector3(8.5f, 4.2f, 0f),  new Vector3(0.75f, 6.2f, 1.4f), maroonMat, true);

        if (archPhotoMat != null)
        {
            CreatePhotoQuad("ArchPhoto_Front", beam.transform, new Vector3(0f, 6.75f, -0.97f), 0f,   new Vector3(12.2f, 1.25f, 1f), archPhotoMat);
            CreatePhotoQuad("ArchPhoto_Back",  beam.transform, new Vector3(0f, 6.75f,  0.97f), 180f, new Vector3(12.2f, 1.25f, 1f), archPhotoMat);
        }
        else
        {
            AddSignText("ArchText_Front", beam.transform, new Vector3(0f, 6.85f, -1.02f), 180f, "SANSKAR", 0.14f, Color.white);
            AddSignText("ArchSub_Front",  beam.transform, new Vector3(0f, 6.28f, -1.02f), 180f, "Educational Group", 0.065f, new Color(0.96f, 0.92f, 0.80f));
            AddSignText("ArchText_Back",  beam.transform, new Vector3(0f, 6.85f,  1.02f), 0f,   "SANSKAR", 0.14f, Color.white);
            AddSignText("ArchSub_Back",   beam.transform, new Vector3(0f, 6.28f,  1.02f), 0f,   "Educational Group", 0.065f, new Color(0.96f, 0.92f, 0.80f));
        }

        // 3. Guard Booth tucked beside Left Pillar
        GameObject booth = new GameObject("Security_Guard_Booth");
        booth.transform.SetParent(root.transform, false);
        booth.transform.localPosition = new Vector3(-9.2f, 0f, 2.2f);
        CreateBox("BoothBody",   booth.transform, new Vector3(0f, 1.35f, 0f),    new Vector3(2.4f, 2.7f, 2.4f), creamStone, true);
        CreateBox("BoothRoof",   booth.transform, new Vector3(0f, 2.80f, 0f),    new Vector3(2.8f, 0.25f, 2.8f), maroonMat, false);
        CreateBox("BoothWindow", booth.transform, new Vector3(0.6f, 1.65f, -1.21f), new Vector3(1.2f, 0.95f, 0.06f), glassMat, false);

        // 4. Deep-Blue Courses Banner Wall on the Right Approach (Real Photo Texture!)
        GameObject banner = new GameObject("Courses_Blue_BannerWall");
        banner.transform.SetParent(root.transform, false);
        banner.transform.localPosition = new Vector3(16.5f, 0f, -6.5f);
        banner.transform.localRotation = Quaternion.Euler(0f, 10f, 0f);
        CreateBox("BrickBase",   banner.transform, new Vector3(0f, 0.35f, 0f),    new Vector3(20.0f, 0.70f, 0.55f), brickMat, true);
        CreateBox("BlueBoard",   banner.transform, new Vector3(0f, 1.65f, 0f),    new Vector3(19.6f, 1.90f, 0.28f), blueBanner, true);
        CreateBox("SilverFrame", banner.transform, new Vector3(0f, 2.62f, 0f),    new Vector3(19.8f, 0.10f, 0.34f), ironMat, false);
        if (bannerPhotoMat != null)
        {
            CreatePhotoQuad("CoursesPhoto_Front", banner.transform, new Vector3(0f, 1.65f, -0.15f), 0f, new Vector3(19.4f, 1.85f, 1f), bannerPhotoMat);
        }
        else
        {
            AddSignText("CoursesText", banner.transform, new Vector3(0f, 1.68f, -0.18f), 180f,
                "B.TECH | B.PHARM | BBA | BCA | B.COM | B.ARCH | BFD | MBA | MCA | DIPLOMA | D.PHARM", 0.052f, Color.white);
        }

        // 5. Two Tall Highway Billboards (Real Photo Texture!)
        BuildHighwayBillboard("Billboard_Left",  root.transform, new Vector3(-16.5f, 0f, -8.5f), -18f, ironMat, boardWhite, blueBanner, bbPhotoMat);
        BuildHighwayBillboard("Billboard_Right", root.transform, new Vector3( 24.5f, 0f, -9.5f),  12f, ironMat, boardWhite, blueBanner, bbPhotoMat);

        // 6. Brick Boundary Walls + Iron Grill Fence left & right of Gate
        BuildBoundaryFence("Fence_Left",  root.transform, new Vector3(-22f, 0f, 0f), 28f, brickMat, ironMat);
        BuildBoundaryFence("Fence_Right", root.transform, new Vector3( 22f, 0f, 0f), 28f, brickMat, ironMat);

        // 7. Black-and-White Striped Highway Curb along the Gate Apron (z = -12.5 local)
        GameObject curbGroup = new GameObject("NH24_Striped_Curb");
        curbGroup.transform.SetParent(root.transform, false);
        for (int i = -14; i <= 14; i++)
        {
            Material m = (i % 2 == 0) ? curbBlack : curbWhite;
            CreateBox($"CurbBlock_{i}", curbGroup.transform, new Vector3(i * 1.4f, 0.14f, -12.8f), new Vector3(1.38f, 0.28f, 0.48f), m, true);
        }
    }

    private static void BuildGatePillar(
        string name, Transform parent, Vector3 pos,
        Material creamStone, Material plinthMat, Material darkNiche, Material maroonMat)
    {
        GameObject p = new GameObject(name);
        p.transform.SetParent(parent, false);
        p.transform.localPosition = pos;

        // Stepped base plinth
        CreateBox("Plinth", p.transform, new Vector3(0f, 0.35f, 0f), new Vector3(2.15f, 0.70f, 2.15f), plinthMat, true);
        // Main pillar shaft
        CreateBox("Shaft",  p.transform, new Vector3(0f, 3.60f, 0f), new Vector3(1.65f, 6.20f, 1.65f), creamStone, true);
        // Maroon collar cap
        CreateBox("Collar", p.transform, new Vector3(0f, 6.25f, 0f), new Vector3(1.88f, 0.35f, 1.88f), maroonMat, false);

        // 3 Dark Recessed Architectural Niches going up the pillar (matching Street View!)
        for (int i = 0; i < 3; i++)
        {
            float y = 1.65f + i * 1.55f;
            CreateBox($"Niche_{i}", p.transform, new Vector3(0f, y, 0f), new Vector3(0.75f, 0.92f, 1.72f), darkNiche, false);
        }
    }

    private static void BuildHighwayBillboard(
        string name, Transform parent, Vector3 pos, float yaw,
        Material ironMat, Material boardWhite, Material blueBanner, Material bbPhotoMat)
    {
        GameObject bb = new GameObject(name);
        bb.transform.SetParent(parent, false);
        bb.transform.localPosition = pos;
        bb.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);

        CreateBox("Pole",       bb.transform, new Vector3(0f, 2.8f, 0f),     new Vector3(0.32f, 5.6f, 0.32f), ironMat, true);
        CreateBox("BoardFrame", bb.transform, new Vector3(0f, 5.2f, 0f),     new Vector3(9.4f, 3.6f, 0.25f),  ironMat, false);
        CreateBox("BoardFace",  bb.transform, new Vector3(0f, 5.2f, -0.05f), new Vector3(9.0f, 3.2f, 0.22f),  boardWhite, false);

        if (bbPhotoMat != null)
        {
            CreatePhotoQuad("BB_Photo", bb.transform, new Vector3(0f, 5.2f, -0.17f), 0f, new Vector3(8.95f, 3.15f, 1f), bbPhotoMat);
        }
        else
        {
            CreateBox("BottomStrip", bb.transform, new Vector3(0f, 3.85f, -0.08f), new Vector3(9.0f, 0.55f, 0.24f), blueBanner, false);
            AddSignText("BB_Title", bb.transform, new Vector3(0f, 5.75f, -0.20f), 180f, "SANSKAR", 0.14f, new Color(0.08f, 0.18f, 0.46f));
            AddSignText("BB_Sub",   bb.transform, new Vector3(0f, 4.95f, -0.20f), 180f, "Educational Group", 0.08f, new Color(0.14f, 0.48f, 0.22f));
            AddSignText("BB_Url",   bb.transform, new Vector3(0f, 3.85f, -0.22f), 180f, "sanskareducationalgroup.ac.in", 0.05f, Color.white);
        }
    }

    private static Material LoadPhotoSignMat(string assetPath)
    {
        Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
        if (tex == null) return null;
        tex.filterMode = FilterMode.Trilinear;
        tex.anisoLevel = 16;
        Material m = MakeURP(Color.white, 0.20f, 0f);
        if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", tex);
        return m;
    }

    private static void CreatePhotoQuad(string name, Transform parent, Vector3 localPos, float localYaw, Vector3 localScale, Material mat)
    {
        GameObject q = GameObject.CreatePrimitive(PrimitiveType.Quad);
        q.name = name;
        Collider c = q.GetComponent<Collider>();
        if (c != null) Object.DestroyImmediate(c);
        q.transform.SetParent(parent, false);
        q.transform.localPosition = localPos;
        q.transform.localRotation = Quaternion.Euler(0f, localYaw, 0f);
        q.transform.localScale = localScale;
        q.GetComponent<Renderer>().sharedMaterial = mat;
    }

    private static void BuildBoundaryFence(string name, Transform parent, Vector3 centerPos, float length, Material brickMat, Material ironMat)
    {
        GameObject f = new GameObject(name);
        f.transform.SetParent(parent, false);
        f.transform.localPosition = centerPos;

        CreateBox("BrickWall", f.transform, new Vector3(0f, 0.75f, 0f), new Vector3(length, 1.5f, 0.42f), brickMat, true);
        CreateBox("TopRail",   f.transform, new Vector3(0f, 2.35f, 0f), new Vector3(length, 0.08f, 0.08f), ironMat, false);

        int bars = Mathf.FloorToInt(length / 0.85f);
        for (int i = -bars / 2; i <= bars / 2; i++)
        {
            CreateBox($"Bar_{i}", f.transform, new Vector3(i * 0.85f, 1.95f, 0f), new Vector3(0.06f, 0.90f, 0.06f), ironMat, false);
        }
    }

    private static void AddSignText(string name, Transform parent, Vector3 localPos, float localYaw, string text, float charSize, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localRotation = Quaternion.Euler(0f, localYaw, 0f);

        TextMesh tm = go.AddComponent<TextMesh>();
        tm.text = text;
        tm.fontSize = 64;
        tm.characterSize = charSize;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.fontStyle = FontStyle.Bold;
        tm.color = color;
    }

    private static void CreateBox(string name, Transform parent, Vector3 localPos, Vector3 localScale, Material mat, bool keepCollider)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        if (!keepCollider)
        {
            Collider c = go.GetComponent<Collider>();
            if (c != null) Object.DestroyImmediate(c);
        }
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = localScale;
        go.GetComponent<Renderer>().sharedMaterial = mat;
    }

    private static Material MakeURP(Color color, float smoothness, float metallic)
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
}
