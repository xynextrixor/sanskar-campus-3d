using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

/// <summary>
/// Makes all 8 major Sanskar Campus buildings enterable with real hinged doors
/// from 'Free Wood Door Pack' + furnished lit interiors + doorway wall colliders!
/// </summary>
public static class SetupCampusDoorsAndInteriors
{
    private struct BuildingEntry
    {
        public string name;
        public Vector3 center;
        public Vector3 size; // interior W, H, D
        public Vector3 doorPos;
        public float doorYaw; // facing outward from building
        public BuildingEntry(string name, Vector3 center, Vector3 size, Vector3 doorPos, float doorYaw)
        {
            this.name = name; this.center = center; this.size = size; this.doorPos = doorPos; this.doorYaw = doorYaw;
        }
    }

    public static void Setup()
    {
        GameObject campus = GameObject.Find("SanskarCampus_Root");
        if (campus == null) return;

        // Clean up any previous doors/interiors
        GameObject oldRoot = GameObject.Find("Campus_Enterable_Buildings");
        if (oldRoot != null) Object.DestroyImmediate(oldRoot);
        GameObject root = new GameObject("Campus_Enterable_Buildings");

        // 1. Remove blocking solid MeshColliders on building boxes so player can enter through doorways
        foreach (MeshCollider mc in campus.GetComponentsInChildren<MeshCollider>(true))
        {
            string low = mc.gameObject.name.ToLowerInvariant();
            if (low.Contains("ground") || low.Contains("road") || low.Contains("highway") || low.Contains("lawn"))
                continue;
            Bounds b = mc.sharedMesh != null ? mc.sharedMesh.bounds : new Bounds();
            Vector3 s = mc.transform.lossyScale;
            if (Mathf.Abs(b.size.y * s.y) > 3.5f)
                Object.DestroyImmediate(mc);
        }

        // 2. Load Free Wood Door Pack FBX & convert its materials to URP Lit (zero pink!)
        GameObject doorFbx = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Free Wood Door Pack/Mesh/Wood_Door.FBX");
        Material doorMat = LoadAndConvertDoorMaterial("Assets/Free Wood Door Pack/Materials/Door_4_Materials/Door_4_Coffe.mat", new Color(0.42f, 0.25f, 0.14f));
        Material knobMat = LoadAndConvertDoorMaterial("Assets/Free Wood Door Pack/Materials/Door_Knob_Material/Bronze.mat", new Color(0.75f, 0.58f, 0.25f));
        ConvertAllDoorPackMaterialsToURP();

        // 3. Shared Interior Materials
        Material floorMat = MakeURPMaterial(new Color(0.86f, 0.84f, 0.78f), 0.45f, 0.05f);
        Material wallMat  = MakeURPMaterial(new Color(0.94f, 0.93f, 0.90f), 0.15f, 0f);
        Material deskMat  = MakeURPMaterial(new Color(0.55f, 0.36f, 0.20f), 0.35f, 0f);
        Material boardMat = MakeURPMaterial(new Color(0.12f, 0.32f, 0.20f), 0.25f, 0f);

        // 4. All 8 Campus Buildings with exact blueprint positions & entrances
        BuildingEntry[] buildings =
        {
            new BuildingEntry("Admin_Library",    new Vector3( 41f, 0f,  22f), new Vector3(34f, 4.2f, 16f), new Vector3( 41f, 0f,  13.5f), 180f),
            new BuildingEntry("SCET_Main",        new Vector3( 42f, 0f,  42f), new Vector3(28f, 4.2f, 11f), new Vector3( 42f, 0f,  35.5f), 180f),
            new BuildingEntry("SCET_WestWing",    new Vector3( 20f, 0f,  66f), new Vector3(12f, 4.2f, 34f), new Vector3( 13f, 0f,  66.0f), -90f),
            new BuildingEntry("Pharmacy_Mgmt",    new Vector3( 64f, 0f, -32f), new Vector3(20f, 4.2f, 28f), new Vector3( 52f, 0f, -32.0f), -90f),
            new BuildingEntry("Hostel_Block",     new Vector3(-53f, 0f, 108f), new Vector3(24f, 4.0f, 10f), new Vector3(-53f, 0f, 102.0f), 180f),
            new BuildingEntry("West_Wing",        new Vector3(-118f, 0f, 38f), new Vector3(15f, 4.0f, 28f), new Vector3(-109f, 0f,  38.0f),  90f),
            new BuildingEntry("Utility_Hall",     new Vector3(-42f, 0f, -84f), new Vector3(12f, 4.0f, 20f), new Vector3(-42f, 0f, -72.0f),   0f),
            new BuildingEntry("Workshop_Labs",    new Vector3( -6f, 0f, -92f), new Vector3(10f, 4.0f, 10f), new Vector3( -6f, 0f, -86.0f),   0f),
            new BuildingEntry("Courtyard_Block",  new Vector3(114f, 0f, -22f), new Vector3(16f, 4.2f, 30f), new Vector3(104f, 0f, -22.0f), -90f),
        };

        foreach (BuildingEntry b in buildings)
        {
            BuildEnterableBuilding(b, root.transform, doorFbx, doorMat, knobMat, floorMat, wallMat, deskMat, boardMat);
        }

        SetupWholeGame.ShowDialog(
            "All Buildings Enterable!",
            $"• Added interactive Wood Doors + furnished lit interiors to all {buildings.Length} campus buildings!\n" +
            "• Walk up to any door (or press E) to open and explore inside!\n\n" +
            "Press Ctrl+S to save, then hit PLAY!",
            "Awesome!"
        );
    }

    private static void BuildEnterableBuilding(
        BuildingEntry b, Transform parent, GameObject doorFbx,
        Material doorMat, Material knobMat, Material floorMat, Material wallMat, Material deskMat, Material boardMat)
    {
        GameObject bRoot = new GameObject(b.name);
        bRoot.transform.SetParent(parent, false);

        // Interior Floor (at y = 0.03 so above ground plane)
        CreateBox("Interior_Floor", bRoot.transform, new Vector3(b.center.x, 0.03f, b.center.z), new Vector3(b.size.x, 0.06f, b.size.z), floorMat, false);

        // Interior Ceiling + Warm Light
        CreateBox("Interior_Ceiling", bRoot.transform, new Vector3(b.center.x, b.size.y, b.center.z), new Vector3(b.size.x, 0.15f, b.size.z), wallMat, false);
        GameObject lightObj = new GameObject("Interior_Light");
        lightObj.transform.SetParent(bRoot.transform, false);
        lightObj.transform.position = new Vector3(b.center.x, b.size.y - 0.45f, b.center.z);
        Light pl = lightObj.AddComponent<Light>();
        pl.type = LightType.Point;
        pl.range = Mathf.Max(b.size.x, b.size.z) * 0.9f;
        pl.intensity = 18f;
        pl.color = new Color(1.0f, 0.94f, 0.82f);

        // 4 Perimeter Wall Colliders (invisible so the real brick/window GLB building facade stays visible outside!)
        float halfX = b.size.x * 0.5f;
        float halfZ = b.size.z * 0.5f;
        float wallH = b.size.y;
        float wallT = 0.35f;

        bool doorOnNorth = b.doorPos.z < b.center.z - halfZ * 0.5f;
        bool doorOnSouth = b.doorPos.z > b.center.z + halfZ * 0.5f;
        bool doorOnWest  = b.doorPos.x < b.center.x - halfX * 0.5f;
        bool doorOnEast  = b.doorPos.x > b.center.x + halfX * 0.5f;

        BuildWallWithOptionalDoor("Wall_North", bRoot.transform, new Vector3(b.center.x, wallH * 0.5f, b.center.z - halfZ), b.size.x, wallH, wallT, true, doorOnNorth);
        BuildWallWithOptionalDoor("Wall_South", bRoot.transform, new Vector3(b.center.x, wallH * 0.5f, b.center.z + halfZ), b.size.x, wallH, wallT, true, doorOnSouth);
        BuildWallWithOptionalDoor("Wall_West",  bRoot.transform, new Vector3(b.center.x - halfX, wallH * 0.5f, b.center.z), b.size.z, wallH, wallT, false, doorOnWest);
        BuildWallWithOptionalDoor("Wall_East",  bRoot.transform, new Vector3(b.center.x + halfX, wallH * 0.5f, b.center.z), b.size.z, wallH, wallT, false, doorOnEast);

        // Furnish with Classroom/Office Desks + Whiteboard
        CreateBox("Whiteboard", bRoot.transform, new Vector3(b.center.x, 2.0f, b.center.z + (doorOnSouth ? -halfZ + 0.3f : halfZ - 0.3f)), new Vector3(3.6f, 1.4f, 0.12f), boardMat, false);
        for (int row = -1; row <= 1; row += 2)
        {
            for (int col = -1; col <= 1; col += 2)
            {
                Vector3 deskPos = new Vector3(b.center.x + col * (b.size.x * 0.22f), 0.42f, b.center.z + row * (b.size.z * 0.20f));
                CreateBox($"Desk_{row}_{col}", bRoot.transform, deskPos, new Vector3(1.6f, 0.78f, 0.85f), deskMat, true);
            }
        }

        // Place Double Hinged Wood Doors in the doorway!
        PlaceInteractiveDoubleDoor(bRoot.transform, b.doorPos, b.doorYaw, doorFbx, doorMat, knobMat);
    }

    private static void BuildWallWithOptionalDoor(
        string name, Transform parent, Vector3 wallCenter, float length, float height, float thickness, bool alongX, bool hasDoor)
    {
        if (!hasDoor)
        {
            Vector3 scale = alongX ? new Vector3(length, height, thickness) : new Vector3(thickness, height, length);
            CreateInvisibleCollider(name, parent, wallCenter, scale);
            return;
        }

        float gap = 2.6f;
        float sideLen = Mathf.Max(0.5f, (length - gap) * 0.5f);
        float offset = (gap + sideLen) * 0.5f;

        Vector3 leftPos  = wallCenter + (alongX ? new Vector3(-offset, 0f, 0f) : new Vector3(0f, 0f, -offset));
        Vector3 rightPos = wallCenter + (alongX ? new Vector3( offset, 0f, 0f) : new Vector3(0f, 0f,  offset));
        Vector3 sideScale = alongX ? new Vector3(sideLen, height, thickness) : new Vector3(thickness, height, sideLen);

        CreateInvisibleCollider(name + "_L", parent, leftPos, sideScale);
        CreateInvisibleCollider(name + "_R", parent, rightPos, sideScale);

        // Header above door
        float doorH = 2.5f;
        float headerH = Mathf.Max(0.4f, height - doorH);
        Vector3 headerPos = new Vector3(wallCenter.x, doorH + headerH * 0.5f, wallCenter.z);
        Vector3 headerScale = alongX ? new Vector3(gap, headerH, thickness) : new Vector3(thickness, headerH, gap);
        CreateInvisibleCollider(name + "_Header", parent, headerPos, headerScale);
    }

    private static void CreateInvisibleCollider(string name, Transform parent, Vector3 localPos, Vector3 localScale)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        BoxCollider bc = go.AddComponent<BoxCollider>();
        bc.size = localScale;
    }

    private static void PlaceInteractiveDoubleDoor(Transform parent, Vector3 pos, float yaw, GameObject doorFbx, Material doorMat, Material knobMat)
    {
        GameObject doorFrame = new GameObject("Entrance_DoubleDoor");
        doorFrame.transform.SetParent(parent, false);
        doorFrame.transform.position = new Vector3(pos.x, 0.04f, pos.z);
        doorFrame.transform.rotation = Quaternion.Euler(0f, yaw, 0f);

        // Left & Right Door Leaves (hinged at outer edges +/-1.25m)
        SpawnDoorLeaf("DoorLeaf_L", doorFrame.transform, new Vector3(-1.22f, 0f, 0f), +1f, -92f, doorFbx, doorMat, knobMat);
        SpawnDoorLeaf("DoorLeaf_R", doorFrame.transform, new Vector3( 1.22f, 0f, 0f), -1f, +92f, doorFbx, doorMat, knobMat);
    }

    private static void SpawnDoorLeaf(string name, Transform parent, Vector3 hingeLocalPos, float inwardDir, float openAngle, GameObject doorFbx, Material doorMat, Material knobMat)
    {
        GameObject pivot = new GameObject(name);
        pivot.transform.SetParent(parent, false);
        pivot.transform.localPosition = hingeLocalPos;

        if (doorFbx != null)
        {
            GameObject mesh = (GameObject)PrefabUtility.InstantiatePrefab(doorFbx, pivot.transform);
            mesh.name = "WoodDoorMesh";
            // Fit Wood_Door.FBX cleanly into 1.22m wide x 2.45m tall leaf
            Renderer[] rs = mesh.GetComponentsInChildren<Renderer>(true);
            if (rs.Length > 0)
            {
                Bounds b = rs[0].bounds;
                for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
                float sx = b.size.x > 0.05f ? 1.20f / b.size.x : 1f;
                float sy = b.size.y > 0.05f ? 2.42f / b.size.y : 1f;
                float sz = b.size.z > 0.05f ? 0.10f / b.size.z : 1f;
                mesh.transform.localScale = new Vector3(sx, sy, sz);
                mesh.transform.localPosition = new Vector3(inwardDir * 0.60f, 0f, 0f);

                foreach (Renderer r in rs)
                {
                    Material[] ms = new Material[r.sharedMaterials.Length];
                    for (int k = 0; k < ms.Length; k++) ms[k] = doorMat;
                    r.sharedMaterials = ms;
                }
            }
        }
        else
        {
            CreateBox("DoorSlab", pivot.transform, new Vector3(inwardDir * 0.60f, 1.21f, 0f), new Vector3(1.20f, 2.42f, 0.08f), doorMat, true);
            CreateBox("DoorKnob", pivot.transform, new Vector3(inwardDir * 1.05f, 1.05f, 0.06f), new Vector3(0.08f, 0.08f, 0.08f), knobMat, false);
        }

        CampusInteractiveDoor doorScript = pivot.AddComponent<CampusInteractiveDoor>();
        doorScript.doorPivot = pivot.transform;
        doorScript.openAngle = openAngle;
        doorScript.triggerDistance = 3.6f;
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
        Renderer r = go.GetComponent<Renderer>();
        if (r != null) r.sharedMaterial = mat;
    }

    private static Material LoadAndConvertDoorMaterial(string path, Color fallbackColor)
    {
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m != null && urpLit != null)
        {
            if (!m.shader.name.StartsWith("Universal Render Pipeline/"))
            {
                Texture mainTex = m.HasProperty("_MainTex") ? m.GetTexture("_MainTex") : null;
                Texture bumpTex = m.HasProperty("_BumpMap") ? m.GetTexture("_BumpMap") : null;
                Color col = m.HasProperty("_Color") ? m.GetColor("_Color") : fallbackColor;
                m.shader = urpLit;
                if (mainTex != null && m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", mainTex);
                if (bumpTex != null && m.HasProperty("_BumpMap")) { m.SetTexture("_BumpMap", bumpTex); m.EnableKeyword("_NORMALMAP"); }
                if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", col);
                EditorUtility.SetDirty(m);
            }
            return m;
        }
        return MakeURPMaterial(fallbackColor, 0.35f, 0f);
    }

    private static void ConvertAllDoorPackMaterialsToURP()
    {
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLit == null) return;
        string[] guids = AssetDatabase.FindAssets("t:Material", new[] { "Assets/Free Wood Door Pack" });
        foreach (string g in guids)
        {
            string p = AssetDatabase.GUIDToAssetPath(g);
            if (p.Contains("Skybox")) continue;
            Material m = AssetDatabase.LoadAssetAtPath<Material>(p);
            if (m != null && m.shader != null && !m.shader.name.StartsWith("Universal Render Pipeline/"))
            {
                Texture mainTex = m.HasProperty("_MainTex") ? m.GetTexture("_MainTex") : null;
                Color col = m.HasProperty("_Color") ? m.GetColor("_Color") : Color.white;
                m.shader = urpLit;
                if (mainTex != null && m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", mainTex);
                if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", col);
                EditorUtility.SetDirty(m);
            }
        }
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
}
