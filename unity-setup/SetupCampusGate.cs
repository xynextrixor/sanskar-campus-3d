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

        // Hide the old GLB gate, gold arch, and old box cars near (-94, -76) so only the new real gate appears!
        GameObject campus = GameObject.Find("SanskarCampus_Root");
        if (campus != null)
        {
            foreach (Renderer r in campus.GetComponentsInChildren<Renderer>(true))
            {
                string low = r.gameObject.name.ToLowerInvariant();
                Vector3 c = r.bounds.center;
                float distToGate = Vector2.Distance(new Vector2(c.x, c.z), new Vector2(-94f, -76f));
                if (low.Contains("gate") || low.Contains("arch") ||
                    (distToGate < 24f && r.bounds.size.y > 0.6f && r.bounds.size.x < 35f && r.bounds.size.z < 35f))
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

        // 8. N.H. 24 (Hapur Rd) Service Road, Jersey Medians & Walkable Steel Foot-Overbridge (FOB)!
        BuildHighwayAndFootOverbridge(root.transform, curbWhite, curbBlack, ironMat, blueBanner, creamStone);
    }

    [MenuItem("Tools/Sanskar Campus/Fix Straight 3-Part NH-24 Highway")]
    public static void FixStraightThreePartHighway()
    {
        // 1. Replace old crooked Road_NH24_Highway with 3 straight East-West road parts
        GameObject oldHwRoad = GameObject.Find("Road_NH24_Highway");
        Transform roadParent = oldHwRoad != null ? oldHwRoad.transform.parent : null;
        if (oldHwRoad != null) Object.DestroyImmediate(oldHwRoad);

        if (roadParent == null)
        {
            GameObject gr = GameObject.Find("Campus_Ground_And_Roads_3D");
            if (gr != null) roadParent = gr.transform;
            else
            {
                GameObject det = GameObject.Find("Campus_3D_Details");
                if (det != null) roadParent = det.transform;
            }
        }
        if (roadParent == null)
        {
            GameObject holder = new GameObject("Campus_NH24_StraightHighway");
            roadParent = holder.transform;
        }

        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        Material roadMat = new Material(urpLit);
        roadMat.SetColor("_BaseColor", new Color(0.18f, 0.19f, 0.21f));
        if (roadMat.HasProperty("_Smoothness")) roadMat.SetFloat("_Smoothness", 0.12f);

        Material lineMat = new Material(urpLit);
        lineMat.SetColor("_BaseColor", new Color(0.92f, 0.92f, 0.88f));
        if (lineMat.HasProperty("_Smoothness")) lineMat.SetFloat("_Smoothness", 0.2f);

        GameObject hwRoadRoot = new GameObject("Road_NH24_Highway");
        hwRoadRoot.transform.SetParent(roadParent, false);
        hwRoadRoot.transform.position = new Vector3(-20f, 0.015f, -96f);
        hwRoadRoot.transform.rotation = Quaternion.identity;

        // 3 Straight Parallel Parts (East-West, 520m long):
        // Part 1: Service Road (College Side, z = +5.5 -> world Z = -90.5, width 8m)
        CreateBox("NH24_Part1_ServiceRoad", hwRoadRoot.transform, new Vector3(0f, 0f, 5.5f), new Vector3(520f, 0.03f, 8f), roadMat, false);
        // Part 2: Main Highway Westbound (z = -4.0 -> world Z = -100.0, width 8.5m)
        CreateBox("NH24_Part2_Westbound", hwRoadRoot.transform, new Vector3(0f, 0f, -4.0f), new Vector3(520f, 0.03f, 8.5f), roadMat, false);
        // Part 3: Main Highway Eastbound (z = -14.0 -> world Z = -110.0, width 8.5m)
        CreateBox("NH24_Part3_Eastbound", hwRoadRoot.transform, new Vector3(0f, 0f, -14.0f), new Vector3(520f, 0.03f, 8.5f), roadMat, false);

        // Dashed white lane markings on Part 2 and Part 3
        for (float lx = -245f; lx <= 245f; lx += 8f)
        {
            CreateBox($"LaneDash_P2_{lx:0}", hwRoadRoot.transform, new Vector3(lx, 0.02f, -4.0f), new Vector3(4f, 0.01f, 0.22f), lineMat, false);
            CreateBox($"LaneDash_P3_{lx:0}", hwRoadRoot.transform, new Vector3(lx, 0.02f, -14.0f), new Vector3(4f, 0.01f, 0.22f), lineMat, false);
        }

        // 2. Rebuild straight barriers & Foot-Overbridge aligned 100% with the 3 road parts
        GameObject oldFob = GameObject.Find("NH24_HapurRd_And_FootOverbridge");
        Transform gateParent = oldFob != null ? oldFob.transform.parent : null;
        if (oldFob != null) Object.DestroyImmediate(oldFob);
        if (gateParent == null)
        {
            GameObject gate = GameObject.Find("Sanskar_Real_EntryGate");
            if (gate != null) gateParent = gate.transform;
            else gateParent = hwRoadRoot.transform;
        }

        Material curbWhite = MakeURP(new Color(0.92f, 0.92f, 0.90f), 0.25f, 0f);
        Material curbBlack = MakeURP(new Color(0.12f, 0.12f, 0.14f), 0.25f, 0f);
        BuildStraightThreePartBarriersAndFOB(gateParent, curbWhite, curbBlack);

        // 3. Align any existing NH-24 moving traffic straight along Part 2 & Part 3
        GameObject trafficRoot = GameObject.Find("Campus_RoadTraffic");
        if (trafficRoot != null)
        {
            int idx = 0;
            for (int i = 0; i < trafficRoot.transform.childCount; i++)
            {
                Transform c = trafficRoot.transform.GetChild(i);
                if (!c.name.StartsWith("NH24_")) continue;
                CampusRoadVehicle v = c.GetComponent<CampusRoadVehicle>();
                if (v == null) continue;
                bool forward = (idx % 2) == 0;
                float worldZ = forward ? (-108.0f - (idx % 2) * 2.2f) : (-98.0f - (idx % 2) * 2.2f);
                float startX = forward ? -240f : 220f;
                float endX = forward ? 220f : -240f;
                v.pointA = new Vector3(startX, 0.02f, worldZ);
                v.pointB = new Vector3(endX, 0.02f, worldZ);
                c.position = Vector3.Lerp(v.pointA, v.pointB, (idx % 8) / 8f);
                c.rotation = Quaternion.LookRotation((v.pointB - v.pointA).normalized, Vector3.up);
                idx++;
            }
        }

        SetupWholeGame.ShowDialog(
            "Straight 3-Part NH-24 Highway Ready!",
            "Fixed NH-24 Highway straight East-West and divided it cleanly into 3 parts:\n\n" +
            "• Part 1: College Service Road\n" +
            "• Part 2: Main Highway (Westbound)\n" +
            "• Part 3: Main Highway (Eastbound)\n\n" +
            "Your buildings, trees, parked cars, and manual edits were NOT touched!\nPress Ctrl+S to save.",
            "Awesome!"
        );
    }

    private static void BuildStraightThreePartBarriersAndFOB(Transform gateRoot, Material curbWhite, Material curbBlack)
    {
        GameObject hw = new GameObject("NH24_HapurRd_And_FootOverbridge");
        hw.transform.SetParent(gateRoot, false);
        hw.transform.position = new Vector3(-20f, 0f, -96f);
        hw.transform.rotation = Quaternion.identity;

        Material greenSign = MakeURP(new Color(0.06f, 0.42f, 0.20f), 0.25f, 0f);
        Material whiteSteel = MakeURP(new Color(0.86f, 0.88f, 0.90f), 0.45f, 0.4f);
        Material deckMat = MakeURP(new Color(0.55f, 0.56f, 0.58f), 0.2f, 0f);
        Material apronMat = MakeURP(new Color(0.68f, 0.66f, 0.62f), 0.15f, 0f);

        // Concrete Service Apron right in front of Main Gate (gate center ~ x = -74 world -> -54 local)
        CreateBox("Gate_Concrete_Apron", hw.transform, new Vector3(-54f, 0.02f, 11.5f), new Vector3(44f, 0.04f, 12f), apronMat, false);

        // 3 Straight Black-and-White Dividers separating the 3 road parts:
        // - Divider 1 (between Service Road & Part 2 Westbound): z = +0.8 (opening in front of gate -62..-46)
        // - Divider 2 (Center Median between Part 2 & Part 3): z = -9.0
        // - Divider 3 (Far Outer Barrier on South edge of Part 3): z = -18.8
        for (int i = -140; i <= 140; i++)
        {
            float bx = i * 1.6f;
            Material bm = (Mathf.Abs(i) % 2 == 0) ? curbBlack : curbWhite;

            if (bx < -62f || bx > -46f)
                CreateBox($"SvcBarrier_{i}", hw.transform, new Vector3(bx, 0.45f, 0.8f), new Vector3(1.56f, 0.90f, 0.55f), bm, true);

            CreateBox($"CenterMedian_{i}", hw.transform, new Vector3(bx, 0.48f, -9.0f), new Vector3(1.56f, 0.96f, 0.65f), bm, true);
            CreateBox($"FarBarrier_{i}", hw.transform, new Vector3(bx, 0.45f, -18.8f), new Vector3(1.56f, 0.90f, 0.55f), bm, true);
        }

        // Straight Walkable Pedestrian Foot-Overbridge spanning Part 2 & Part 3 (at x = -80 local = -100 world)
        GameObject fob = new GameObject("NH24_FootOverbridge");
        fob.transform.SetParent(hw.transform, false);
        fob.transform.localPosition = new Vector3(-80f, 0f, -9.0f);
        CreateBox("FOB_Deck", fob.transform, new Vector3(0f, 5.6f, 0f), new Vector3(3.2f, 0.3f, 22f), deckMat, true);
        CreateBox("FOB_Pillar_N", fob.transform, new Vector3(0f, 2.8f, 10.2f), new Vector3(0.7f, 5.6f, 0.7f), whiteSteel, true);
        CreateBox("FOB_Pillar_Mid", fob.transform, new Vector3(0f, 2.8f, 0f), new Vector3(0.6f, 5.6f, 0.6f), whiteSteel, true);
        CreateBox("FOB_Pillar_S", fob.transform, new Vector3(0f, 2.8f, -10.2f), new Vector3(0.7f, 5.6f, 0.7f), whiteSteel, true);
        CreateBox("FOB_Roof", fob.transform, new Vector3(0f, 8.0f, 0f), new Vector3(3.4f, 0.14f, 22.4f), whiteSteel, false);
        CreateBox("FOB_Sign", fob.transform, new Vector3(1.65f, 6.7f, 0f), new Vector3(0.12f, 1.3f, 5.0f), greenSign, false);
    }

    private static void BuildHighwayAndFootOverbridge(
        Transform gateRoot, Material curbWhite, Material curbBlack, Material steelMat, Material roofBlue, Material concreteMat)
    {
        // Highway anchor in world space: (-94, 0, -96), rotated +0.24 rad (~+13.75 deg in Unity so +X tilts toward -Z!)
        GameObject hw = new GameObject("NH24_HapurRd_And_FootOverbridge");
        hw.transform.SetParent(gateRoot, false);
        hw.transform.position = new Vector3(-94f, 0f, -96f);
        hw.transform.rotation = Quaternion.Euler(0f, +0.24f * Mathf.Rad2Deg, 0f);

        Material greenSign = MakeURP(new Color(0.06f, 0.42f, 0.20f), 0.25f, 0f);
        Material whiteSteel = MakeURP(new Color(0.86f, 0.88f, 0.90f), 0.45f, 0.4f);
        Material deckMat = MakeURP(new Color(0.55f, 0.56f, 0.58f), 0.2f, 0f);
        Material apronMat = MakeURP(new Color(0.68f, 0.66f, 0.62f), 0.15f, 0f);

        // 1. Concrete Service Apron in front of Sanskar Gate (connecting gate to highway)
        CreateBox("Gate_Concrete_Apron", hw.transform, new Vector3(0f, 0.02f, 6.0f), new Vector3(42f, 0.04f, 16f), apronMat, false);

        // 2. Black-and-White Jersey Barriers along NH-24:
        //    - Service-to-Highway Divider (z = 1.2, leaving 12m opening right in front of gate x = -6..+6)
        //    - Center Median Divider (z = -7.2)
        //    - Far Side Outer Barrier (z = -16.2)
        for (int i = -60; i <= 60; i++)
        {
            float bx = i * 1.6f;
            Material bm = (Mathf.Abs(i) % 2 == 0) ? curbBlack : curbWhite;

            if (Mathf.Abs(bx) > 7.5f)
                CreateBox($"SvcBarrier_{i}", hw.transform, new Vector3(bx, 0.45f, 1.2f), new Vector3(1.56f, 0.90f, 0.55f), bm, true);

            CreateBox($"CenterMedian_{i}", hw.transform, new Vector3(bx, 0.48f, -7.2f), new Vector3(1.56f, 0.96f, 0.65f), bm, true);
            CreateBox($"FarBarrier_{i}",   hw.transform, new Vector3(bx, 0.45f, -16.2f), new Vector3(1.56f, 0.90f, 0.55f), bm, true);
        }

        // 3. Walkable Steel Pedestrian Foot-Overbridge (FOB) spanning NH-24 just left of gate (x = -24)
        GameObject fob = new GameObject("NH24_FootOverbridge");
        fob.transform.SetParent(hw.transform, false);
        fob.transform.localPosition = new Vector3(-24f, 0f, -7.2f); // centered on highway median

        float deckY = 5.6f;
        float spanZ = 21.5f;
        float deckW = 2.8f;

        // Walkable Bridge Deck
        CreateBox("BridgeDeck", fob.transform, new Vector3(0f, deckY, 0f), new Vector3(deckW, 0.28f, spanZ), deckMat, true);

        // Blue Metal Bridge Roof
        CreateBox("BridgeRoof", fob.transform, new Vector3(0f, deckY + 2.55f, 0f), new Vector3(deckW + 0.5f, 0.14f, spanZ + 0.4f), roofBlue, false);

        // Steel Support Towers (College Side, Center Median, Far Side)
        float[] towerZs = { spanZ * 0.5f - 0.6f, 0f, -spanZ * 0.5f + 0.6f };
        foreach (float tz in towerZs)
        {
            CreateBox($"Tower_L_{tz}", fob.transform, new Vector3(-deckW * 0.48f, deckY * 0.5f, tz), new Vector3(0.24f, deckY, 0.24f), whiteSteel, true);
            CreateBox($"Tower_R_{tz}", fob.transform, new Vector3( deckW * 0.48f, deckY * 0.5f, tz), new Vector3(0.24f, deckY, 0.24f), whiteSteel, true);
        }

        // Side Truss Railings & Vertical Truss Posts along Bridge
        CreateBox("TrussTop_L", fob.transform, new Vector3(-deckW * 0.48f, deckY + 2.35f, 0f), new Vector3(0.12f, 0.12f, spanZ), whiteSteel, false);
        CreateBox("TrussTop_R", fob.transform, new Vector3( deckW * 0.48f, deckY + 2.35f, 0f), new Vector3(0.12f, 0.12f, spanZ), whiteSteel, false);
        CreateBox("TrussMid_L", fob.transform, new Vector3(-deckW * 0.48f, deckY + 1.15f, 0f), new Vector3(0.08f, 0.08f, spanZ), whiteSteel, true);
        CreateBox("TrussMid_R", fob.transform, new Vector3( deckW * 0.48f, deckY + 1.15f, 0f), new Vector3(0.08f, 0.08f, spanZ), whiteSteel, true);
        for (float z = -spanZ * 0.46f; z <= spanZ * 0.46f; z += 2.2f)
        {
            CreateBox($"Post_L_{z}", fob.transform, new Vector3(-deckW * 0.48f, deckY + 1.2f, z), new Vector3(0.10f, 2.35f, 0.10f), whiteSteel, false);
            CreateBox($"Post_R_{z}", fob.transform, new Vector3( deckW * 0.48f, deckY + 1.2f, z), new Vector3(0.10f, 2.35f, 0.10f), whiteSteel, false);
        }

        // Green '1033' Helpline Sign on Bridge Truss
        CreateBox("Sign_1033", fob.transform, new Vector3(deckW * 0.54f, deckY + 1.25f, 4.5f), new Vector3(0.08f, 1.4f, 1.8f), greenSign, false);
        AddSignText("Text_1033", fob.transform, new Vector3(deckW * 0.60f, deckY + 1.25f, 4.5f), -90f, "1033", 0.09f, Color.white);

        // Walkable Staircase Ramps on Both Sides (College Side +Z and Far Side -Z)
        BuildFOBStairRamp("Stairs_CollegeSide", fob.transform, new Vector3(0f, 0f,  spanZ * 0.5f), +1f, deckY, deckW, concreteMat, whiteSteel, roofBlue);
        BuildFOBStairRamp("Stairs_FarSide",     fob.transform, new Vector3(0f, 0f, -spanZ * 0.5f), -1f, deckY, deckW, concreteMat, whiteSteel, roofBlue);

        // 4. Green Highway Overhead Direction Sign ('Hapur 21 | Moradabad 131')
        GameObject hwSign = new GameObject("NH24_Direction_Sign");
        hwSign.transform.SetParent(hw.transform, false);
        hwSign.transform.localPosition = new Vector3(-34f, 0f, 1.5f);
        CreateBox("SignPole",  hwSign.transform, new Vector3(0f, 3.2f, 0f),    new Vector3(0.24f, 6.4f, 0.24f), steelMat, true);
        CreateBox("GreenBoard",hwSign.transform, new Vector3(0f, 5.2f, 0f),    new Vector3(4.6f, 2.0f, 0.16f), greenSign, false);
        AddSignText("DirText", hwSign.transform, new Vector3(0f, 5.25f, -0.11f), 180f, "Hapur 21 km\nMoradabad 131 km", 0.065f, Color.white);
    }

    private static void BuildFOBStairRamp(
        string name, Transform parent, Vector3 topEdge, float zDir, float height, float width,
        Material stepMat, Material railMat, Material canopyMat)
    {
        GameObject sr = new GameObject(name);
        sr.transform.SetParent(parent, false);
        sr.transform.localPosition = topEdge;

        float run = 9.5f;
        float len = Mathf.Sqrt(run * run + height * height);
        float pitchDeg = Mathf.Atan2(height, run) * Mathf.Rad2Deg;

        // Smooth invisible walkable ramp collider so CharacterController walks up & down effortlessly
        GameObject ramp = new GameObject("WalkableRampCollider");
        ramp.transform.SetParent(sr.transform, false);
        ramp.transform.localPosition = new Vector3(0f, height * 0.5f, zDir * run * 0.5f);
        ramp.transform.localRotation = Quaternion.Euler(zDir * pitchDeg, 0f, 0f);
        BoxCollider bc = ramp.AddComponent<BoxCollider>();
        bc.size = new Vector3(width * 0.92f, 0.24f, len + 0.5f);

        // Visible stair steps
        int steps = 20;
        for (int s = 0; s < steps; s++)
        {
            float t = (s + 0.5f) / steps;
            float sy = height * (1f - t);
            float sz = zDir * run * t;
            CreateBox($"Step_{s}", sr.transform, new Vector3(0f, sy, sz), new Vector3(width * 0.90f, 0.24f, run / steps + 0.08f), stepMat, false);
        }

        // Angled Side Handrails & Canopy Roof over Stairs
        CreateBox("Canopy", sr.transform, new Vector3(0f, height * 0.5f + 2.35f, zDir * run * 0.5f), new Vector3(width + 0.3f, 0.12f, len), canopyMat, false)
            .transform.localRotation = Quaternion.Euler(zDir * pitchDeg, 0f, 0f);
        CreateBox("Rail_L", sr.transform, new Vector3(-width * 0.46f, height * 0.5f + 1.0f, zDir * run * 0.5f), new Vector3(0.08f, 0.10f, len), railMat, false)
            .transform.localRotation = Quaternion.Euler(zDir * pitchDeg, 0f, 0f);
        CreateBox("Rail_R", sr.transform, new Vector3( width * 0.46f, height * 0.5f + 1.0f, zDir * run * 0.5f), new Vector3(0.08f, 0.10f, len), railMat, false)
            .transform.localRotation = Quaternion.Euler(zDir * pitchDeg, 0f, 0f);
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

    private static GameObject CreateBox(string name, Transform parent, Vector3 localPos, Vector3 localScale, Material mat, bool keepCollider)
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
        return go;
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
