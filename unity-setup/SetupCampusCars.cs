using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

/// <summary>
/// One-click Parked Cars + Moving Road Traffic Setup for Sanskar Campus!
/// Menu:  Tools -> Sanskar Campus -> Add Cars on Roads & Parking
/// </summary>
public static class SetupCampusCars
{
    private struct ParkingZone
    {
        public string name;
        public float x, z, w, d;
        public int cars;
        public bool vertical;
        public ParkingZone(string name, float x, float z, float w, float d, int cars, bool vertical)
        {
            this.name = name; this.x = x; this.z = z; this.w = w; this.d = d; this.cars = cars; this.vertical = vertical;
        }
    }

    private static readonly Color[] CarColors =
    {
        new Color(0.73f, 0.17f, 0.15f), // Crimson Red
        new Color(0.11f, 0.31f, 0.54f), // Deep Blue
        new Color(0.92f, 0.92f, 0.90f), // Pearl White
        new Color(0.23f, 0.26f, 0.29f), // Slate Grey
        new Color(0.79f, 0.54f, 0.17f), // Gold / Amber
        new Color(0.15f, 0.42f, 0.29f), // Emerald Green
        new Color(0.55f, 0.58f, 0.62f), // Silver
    };

    [MenuItem("Tools/Sanskar Campus/Add Cars on Roads & Parking")]
    public static void Setup()
    {
        List<GameObject> importedCars = FindImportedVehiclePrefabs();
        bool useImported = importedCars.Count > 0;

        // Clean up any previous generated cars
        GameObject oldParked = GameObject.Find("Campus_ParkedCars");
        if (oldParked != null) Object.DestroyImmediate(oldParked);
        GameObject oldTraffic = GameObject.Find("Campus_RoadTraffic");
        if (oldTraffic != null) Object.DestroyImmediate(oldTraffic);

        GameObject parkedRoot = new GameObject("Campus_ParkedCars");
        GameObject trafficRoot = new GameObject("Campus_RoadTraffic");

        // 1. Exact blueprint Parking Zones (31 parked cars)
        ParkingZone[] zones =
        {
            new ParkingZone("MainGate_Parking",   -94f, -64f, 24f, 18f, 5, false),
            new ParkingZone("North_Parking",      -64f, -72f, 22f, 10f, 4, false),
            new ParkingZone("Pharmacy_Parking",    64f, -10f, 26f, 10f, 5, false),
            new ParkingZone("SCET_East_Parking",   80f,  50f, 11f, 68f, 7, true),
            new ParkingZone("NE_Donut_Parking",   124f, -56f, 42f, 14f, 6, false),
            new ParkingZone("WestBldg_Parking",  -116f,  16f, 20f, 10f, 4, false),
        };

        int parkedCount = 0;
        for (int zIdx = 0; zIdx < zones.Length; zIdx++)
        {
            ParkingZone z = zones[zIdx];
            for (int i = 0; i < z.cars; i++)
            {
                float frac = z.cars > 1 ? (float)i / (z.cars - 1) - 0.5f : 0f;
                Vector3 pos;
                float yaw;
                if (z.vertical)
                {
                    pos = new Vector3(z.x, 0.02f, z.z + frac * (z.d - 10f));
                    yaw = 90f;
                }
                else
                {
                    pos = new Vector3(z.x + frac * (z.w - 6f), 0.02f, z.z);
                    yaw = 0f;
                }

                Color col = CarColors[(i + zIdx * 2) % CarColors.Length];
                GameObject car = SpawnVehicle($"{z.name}_Car_{i + 1:00}", parkedRoot.transform, pos, Quaternion.Euler(0f, yaw, 0f), col, false, useImported ? importedCars[parkedCount % importedCars.Count] : null);
                parkedCount++;
            }
        }

        // 2. Moving Cars on Campus Internal Roads (Boulevard, Central Cross, West Spine, East Outer)
        int trafficCount = 0;

        // Main Boulevard (East-West, 2 lanes at z = +2.4 and z = -2.4)
        AddMovingCar("Boulevard_Car_01", trafficRoot.transform, new Vector3(-70f, 0.02f, 2.4f),  new Vector3(84f, 0.02f, 2.4f),  0.15f, 9.5f, false, CarColors[0], false, useImported ? importedCars[0] : null);
        AddMovingCar("Boulevard_Car_02", trafficRoot.transform, new Vector3(84f, 0.02f, -2.4f),  new Vector3(-70f, 0.02f, -2.4f), 0.35f, 10.5f, false, CarColors[1], false, useImported ? importedCars[0] : null);
        AddMovingCar("Boulevard_Car_03", trafficRoot.transform, new Vector3(-68f, 0.02f, 2.4f),  new Vector3(82f, 0.02f, 2.4f),  0.65f, 8.8f, false, CarColors[2], false, useImported ? importedCars[0] : null);
        trafficCount += 3;

        // Central Cross Road (North-South at x = +2.2 and x = -2.2)
        AddMovingCar("CrossRoad_Car_01", trafficRoot.transform, new Vector3(2.2f, 0.02f, -56f),  new Vector3(2.2f, 0.02f, 122f),  0.20f, 9.2f, false, CarColors[4], false, useImported ? importedCars[0] : null);
        AddMovingCar("CrossRoad_Car_02", trafficRoot.transform, new Vector3(-2.2f, 0.02f, 122f), new Vector3(-2.2f, 0.02f, -56f), 0.55f, 8.5f, false, CarColors[5], false, useImported ? importedCars[0] : null);
        trafficCount += 2;

        // West Spine Road (North-South at x = -96 +/- 2.1)
        AddMovingCar("WestSpine_Car_01", trafficRoot.transform, new Vector3(-93.9f, 0.02f, -54f), new Vector3(-93.9f, 0.02f, 134f), 0.10f, 9.0f, false, CarColors[3], false, useImported ? importedCars[0] : null);
        AddMovingCar("WestSpine_Car_02", trafficRoot.transform, new Vector3(-98.1f, 0.02f, 134f), new Vector3(-98.1f, 0.02f, -54f), 0.50f, 9.6f, false, CarColors[6], false, useImported ? importedCars[0] : null);
        trafficCount += 2;

        // East Outer Road (North-South at x = 92 +/- 2.0)
        AddMovingCar("EastOuter_Car_01", trafficRoot.transform, new Vector3(94.0f, 0.02f, -64f),  new Vector3(94.0f, 0.02f, 92f),  0.25f, 8.4f, false, CarColors[1], false, useImported ? importedCars[0] : null);
        AddMovingCar("EastOuter_Car_02", trafficRoot.transform, new Vector3(90.0f, 0.02f, 92f),   new Vector3(90.0f, 0.02f, -64f), 0.70f, 9.1f, false, CarColors[0], false, useImported ? importedCars[0] : null);
        trafficCount += 2;

        // 3. N.H. 24 Highway Traffic (diagonal outside Main Gate: anchor (-94, -96), angle 0.24 rad)
        Vector3 hwAnchor = new Vector3(-94f, 0.02f, -96f);
        Quaternion hwRot = Quaternion.Euler(0f, -0.24f * Mathf.Rad2Deg, 0f);
        for (int i = 0; i < 8; i++)
        {
            bool forward = (i % 2) == 0;
            bool isBus = (i == 0 || i == 5);
            float laneZ = forward ? (-14.5f - (i % 2) * 2.4f) : (0.5f - (i % 2) * 2.4f);
            float startX = forward ? -185f : 230f;
            float endX   = forward ? 230f : -185f;
            float t      = (i / 8f);

            Vector3 pA = hwAnchor + hwRot * new Vector3(startX, 0f, laneZ);
            Vector3 pB = hwAnchor + hwRot * new Vector3(endX,   0f, laneZ);
            Color col = isBus ? new Color(0.92f, 0.69f, 0.20f) : CarColors[(i * 3) % CarColors.Length];

            AddMovingCar($"NH24_{(isBus ? "Bus" : "Car")}_{i + 1:00}", trafficRoot.transform, pA, pB, t, isBus ? 13.5f : 18f + (i % 3) * 3f, true, col, isBus, (!isBus && useImported) ? importedCars[i % importedCars.Count] : null);
            trafficCount++;
        }

        EditorUtility.DisplayDialog(
            "Cars Added to Roads & Parking!",
            $"• Placed {parkedCount} parked cars across all 6 campus parking lots!\n" +
            $"• Added {trafficCount} moving cars & college buses on campus roads and N.H. 24!\n\n" +
            "Press Ctrl+S to save, then hit PLAY to see them drive!",
            "Awesome!"
        );
    }

    private static void AddMovingCar(string name, Transform parent, Vector3 pA, Vector3 pB, float startFraction, float speed, bool loopWrap, Color col, bool isBus, GameObject importedPrefab)
    {
        Vector3 startPos = Vector3.Lerp(pA, pB, startFraction);
        Vector3 dir = (pB - pA).normalized;
        Quaternion rot = dir.sqrMagnitude > 0.001f ? Quaternion.LookRotation(dir, Vector3.up) : Quaternion.identity;

        GameObject car = SpawnVehicle(name, parent, startPos, rot, col, isBus, importedPrefab);
        CampusRoadVehicle mover = car.AddComponent<CampusRoadVehicle>();
        mover.pointA = pA;
        mover.pointB = pB;
        mover.speed = speed;
        mover.loopWrap = loopWrap;
    }

    private static GameObject SpawnVehicle(string name, Transform parent, Vector3 pos, Quaternion rot, Color bodyColor, bool isBus, GameObject importedPrefab)
    {
        if (importedPrefab != null)
        {
            GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(importedPrefab, parent);
            inst.name = name;
            inst.transform.position = pos;
            inst.transform.rotation = rot;
            return inst;
        }

        GameObject root = new GameObject(name);
        root.transform.SetParent(parent, false);
        root.transform.position = pos;
        root.transform.rotation = rot;

        Material bodyMat  = MakeURPMaterial(bodyColor, 0.72f, 0.2f);
        Material glassMat = MakeURPMaterial(new Color(0.10f, 0.16f, 0.22f), 0.9f, 0.1f);
        Material tireMat  = MakeURPMaterial(new Color(0.08f, 0.08f, 0.09f), 0.25f, 0f);
        Material rimMat   = MakeURPMaterial(new Color(0.75f, 0.77f, 0.80f), 0.8f, 0.6f);
        Material headMat  = MakeURPMaterial(new Color(1.0f, 0.96f, 0.82f), 0.9f, 0f);
        Material tailMat  = MakeURPMaterial(new Color(0.85f, 0.12f, 0.10f), 0.7f, 0f);

        float w = isBus ? 2.4f : 1.85f;
        float l = isBus ? 8.8f : 4.2f;
        float bodyH = isBus ? 2.15f : 0.70f;
        float bodyY = isBus ? 1.42f : 0.62f;

        // Main lower body (aligned along +Z forward)
        CreatePart("Body", PrimitiveType.Cube, root.transform, new Vector3(0f, bodyY, 0f), new Vector3(w, bodyH, l), bodyMat);

        if (!isBus)
        {
            // Car Cabin + Glass
            CreatePart("Cabin", PrimitiveType.Cube, root.transform, new Vector3(0f, 1.20f, -0.22f), new Vector3(w * 0.84f, 0.56f, l * 0.50f), bodyMat);
            CreatePart("Windshield", PrimitiveType.Cube, root.transform, new Vector3(0f, 1.19f, -0.22f), new Vector3(w * 0.86f, 0.44f, l * 0.52f), glassMat);
        }
        else
        {
            // Bus side/front window strip
            CreatePart("BusWindows", PrimitiveType.Cube, root.transform, new Vector3(0f, 1.85f, 0.05f), new Vector3(w + 0.02f, 0.68f, l * 0.94f), glassMat);
        }

        // Headlights (+Z front) & Taillights (-Z back)
        float lightY = isBus ? 0.85f : 0.62f;
        float frontZ = l * 0.5f + 0.01f;
        float backZ  = -l * 0.5f - 0.01f;
        float lx = w * 0.34f;
        CreatePart("HeadL", PrimitiveType.Cube, root.transform, new Vector3(-lx, lightY, frontZ), new Vector3(0.28f, 0.16f, 0.05f), headMat);
        CreatePart("HeadR", PrimitiveType.Cube, root.transform, new Vector3( lx, lightY, frontZ), new Vector3(0.28f, 0.16f, 0.05f), headMat);
        CreatePart("TailL", PrimitiveType.Cube, root.transform, new Vector3(-lx, lightY, backZ),  new Vector3(0.28f, 0.16f, 0.05f), tailMat);
        CreatePart("TailR", PrimitiveType.Cube, root.transform, new Vector3( lx, lightY, backZ),  new Vector3(0.28f, 0.16f, 0.05f), tailMat);

        // 4 Wheels
        float wx = w * 0.48f;
        float wz = l * 0.31f;
        float wheelScale = isBus ? 0.92f : 0.68f;
        Vector3[] wOffsets =
        {
            new Vector3(-wx, wheelScale * 0.5f,  wz),
            new Vector3( wx, wheelScale * 0.5f,  wz),
            new Vector3(-wx, wheelScale * 0.5f, -wz),
            new Vector3( wx, wheelScale * 0.5f, -wz),
        };
        for (int i = 0; i < 4; i++)
        {
            GameObject wheel = CreatePart($"Wheel_{i}", PrimitiveType.Cylinder, root.transform, wOffsets[i], new Vector3(wheelScale, 0.14f, wheelScale), tireMat);
            wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            GameObject rim = CreatePart($"Rim_{i}", PrimitiveType.Cylinder, wheel.transform, Vector3.zero, new Vector3(0.55f, 1.06f, 0.55f), rimMat);
        }

        // Solid BoxCollider so player bumps into cars naturally
        BoxCollider col = root.AddComponent<BoxCollider>();
        col.center = new Vector3(0f, isBus ? 1.4f : 0.85f, 0f);
        col.size = new Vector3(w, isBus ? 2.6f : 1.55f, l);

        return root;
    }

    private static GameObject CreatePart(string name, PrimitiveType type, Transform parent, Vector3 localPos, Vector3 localScale, Material mat)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name;
        Collider c = part.GetComponent<Collider>();
        if (c != null) Object.DestroyImmediate(c);
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPos;
        part.transform.localScale = localScale;
        Renderer r = part.GetComponent<Renderer>();
        if (r != null) r.sharedMaterial = mat;
        return part;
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

    private static List<GameObject> FindImportedVehiclePrefabs()
    {
        var list = new List<GameObject>();
        string[] guids = AssetDatabase.FindAssets("t:Prefab");
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            string low = path.ToLowerInvariant();
            if (low.Contains("tutorialinfo") || low.Contains("alp_assets") || low.Contains("packages/") ||
                low.Contains("models/sanskar") || low.Contains("air plane") || low.Contains("airplane") ||
                low.Contains("turret") || low.Contains("military"))
                continue;
            if (low.Contains("car") || low.Contains("vehicle") || low.Contains("sedan") || low.Contains("suv") ||
                low.Contains("truck") || low.Contains("bus") || low.Contains("van") || low.Contains("pick up"))
            {
                GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (go != null && go.GetComponentInChildren<Renderer>(true) != null)
                {
                    ConvertPrefabMaterialsToURP(go);
                    list.Add(go);
                }
            }
        }
        return list;
    }

    private static void ConvertPrefabMaterialsToURP(GameObject prefab)
    {
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLit == null) return;
        foreach (Renderer r in prefab.GetComponentsInChildren<Renderer>(true))
        {
            foreach (Material m in r.sharedMaterials)
            {
                if (m == null || m.shader == null) continue;
                string sName = m.shader.name;
                if (sName.StartsWith("Universal Render Pipeline/") || sName.StartsWith("Shader Graphs/")) continue;
                Texture mainTex = m.HasProperty("_MainTex") ? m.GetTexture("_MainTex") : null;
                Color col = m.HasProperty("_Color") ? m.GetColor("_Color") : Color.white;
                m.shader = urpLit;
                if (mainTex != null && m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", mainTex);
                if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", col);
                EditorUtility.SetDirty(m);
            }
        }
    }
}
