using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

/// <summary>
/// One-click Playable 3rd-Person Character + Campus NPCs Setup!
/// Menu:  Tools -> Sanskar Campus -> Setup Playable Character & NPCs
/// Uses your imported Low Poly Character Pack if present, OR builds a clean stylized 3rd-person Student character immediately!
/// </summary>
public static class SetupCampusCharacters
{
    private static readonly Color[] ShirtPalette =
    {
        new Color(0.14f, 0.38f, 0.78f), // Royal blue hoodie (Player)
        new Color(0.80f, 0.22f, 0.22f), // Crimson
        new Color(0.18f, 0.56f, 0.38f), // Forest green
        new Color(0.85f, 0.55f, 0.14f), // Mustard
        new Color(0.45f, 0.26f, 0.68f), // Purple
        new Color(0.18f, 0.52f, 0.62f), // Teal
        new Color(0.22f, 0.24f, 0.28f), // Charcoal
    };

    private static readonly Color[] SkinPalette =
    {
        new Color(0.88f, 0.70f, 0.56f),
        new Color(0.76f, 0.56f, 0.42f),
        new Color(0.94f, 0.79f, 0.67f),
        new Color(0.58f, 0.40f, 0.29f),
    };

    [MenuItem("Tools/Sanskar Campus/Add More NPCs Only")]
    public static void Setup()
    {
        List<GameObject> prefabs = FindCharacterPrefabs();
        bool usingImportedPack = prefabs.Count > 0;
        if (usingImportedPack)
            ConvertCharacterMaterialsToURP(prefabs);

        // 1. Ensure CampusPlayer exists with properly sized CharacterController
        GameObject player = GameObject.Find("CampusPlayer");
        if (player == null)
        {
            player = new GameObject("CampusPlayer");
            player.transform.position = new Vector3(-68f, 0.2f, 0f);
        }

        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc == null) cc = player.AddComponent<CharacterController>();
        cc.height = 1.75f;
        cc.radius = 0.35f;
        cc.center = new Vector3(0f, 0.875f, 0f);
        cc.stepOffset = 0.35f;
        cc.slopeLimit = 45f;

        // Clear any old visual child
        Transform oldVis = player.transform.Find("PlayerCharacterModel");
        if (oldVis != null) Object.DestroyImmediate(oldVis.gameObject);

        RuntimeAnimatorController defaultAnimCtrl = FindCharacterAnimatorController();

        GameObject playerModel;
        if (usingImportedPack)
        {
            playerModel = (GameObject)PrefabUtility.InstantiatePrefab(prefabs[0], player.transform);
            playerModel.name = "PlayerCharacterModel";
            playerModel.transform.localPosition = Vector3.zero;
            playerModel.transform.localRotation = Quaternion.identity;
            StripExtraRuntimeComponents(playerModel);
            EnsureAnimatorController(playerModel, defaultAnimCtrl);
            NormalizeHeight(playerModel, 1.75f);
        }
        else
        {
            playerModel = BuildStylizedStudent("PlayerCharacterModel", ShirtPalette[0], SkinPalette[0], true);
            playerModel.transform.SetParent(player.transform, false);
            playerModel.transform.localPosition = Vector3.zero;
            playerModel.transform.localRotation = Quaternion.identity;
        }

        // Unparent Main Camera so 3rd-person orbit camera moves smoothly behind the character
        Camera cam = Camera.main;
        if (cam == null) cam = Object.FindFirstObjectByType<Camera>();
        if (cam != null && cam.transform.parent == player.transform)
            cam.transform.SetParent(null);

        CampusPlayerController ctrl = player.GetComponent<CampusPlayerController>();
        if (ctrl == null) ctrl = player.AddComponent<CampusPlayerController>();
        ctrl.thirdPerson = true;
        ctrl.characterVisual = playerModel.transform;
        ctrl.playerCamera = cam != null ? cam.transform : null;

        // 2. Spawn 18 strolling Campus NPCs across Main Boulevard, Roundabouts, SCET Courtyard, Lawn & Cricket Ground!
        GameObject oldNpcRoot = GameObject.Find("Campus_NPCs");
        if (oldNpcRoot != null) Object.DestroyImmediate(oldNpcRoot);
        GameObject npcRoot = new GameObject("Campus_NPCs");

        Vector3[] spots =
        {
            // Main Boulevard & Central Roundabout
            new Vector3(-84, 0, -4), new Vector3(-72, 0, 5), new Vector3(-60, 0, 3), new Vector3(-48, 0, -5),
            new Vector3(-38, 0, -3), new Vector3(-26, 0, 4), new Vector3(-16, 0, 4), new Vector3(-6, 0, -3),
            new Vector3(4, 0, -4), new Vector3(14, 0, 5), new Vector3(24, 0, 6), new Vector3(32, 0, -4),
            // SCET Courtyard & Admin/Library
            new Vector3(42, 0, 58), new Vector3(42, 0, 72), new Vector3(34, 0, 64),
            new Vector3(48, 0, 62), new Vector3(36, 0, 76), new Vector3(52, 0, 70),
            new Vector3(24, 0, 50), new Vector3(18, 0, 64),
            // Central Lawn & Gazebo
            new Vector3(-44, 0, -36), new Vector3(-52, 0, -30), new Vector3(-36, 0, -40),
            new Vector3(-22, 0, -34), new Vector3(-12, 0, -28), new Vector3(-60, 0, -22),
            // Architecture & Pharmacy / Management
            new Vector3(28, 0, -28), new Vector3(40, 0, -24), new Vector3(56, 0, -14),
            new Vector3(68, 0, -22), new Vector3(84, 0, -10), new Vector3(96, 0, 12),
            // Sports Ground & Cricket Pitch
            new Vector3(-48, 0, 48), new Vector3(-60, 0, 62), new Vector3(-36, 0, 56),
            new Vector3(-52, 0, 74), new Vector3(-68, 0, 44),
            // Hostel Block & Exhibition Ground
            new Vector3(-53, 0, 102), new Vector3(-44, 0, 96), new Vector3(-64, 0, 98),
            new Vector3(124, 0, 48), new Vector3(114, 0, 56), new Vector3(128, 0, 34),
            // Main Gate Entrance Approach
            new Vector3(-76, 0, -68), new Vector3(-64, 0, -64)
        };

        for (int i = 0; i < spots.Length; i++)
        {
            GameObject npc;
            if (usingImportedPack)
            {
                GameObject p = prefabs[i % prefabs.Count];
                npc = (GameObject)PrefabUtility.InstantiatePrefab(p, npcRoot.transform);
                npc.name = $"Student_NPC_{i + 1:00}";
                npc.transform.position = spots[i];
                npc.transform.rotation = Quaternion.Euler(0f, (i * 53) % 360, 0f);
                StripExtraRuntimeComponents(npc);
                EnsureAnimatorController(npc, defaultAnimCtrl);
                NormalizeHeight(npc, 1.68f + (i % 3) * 0.05f);
            }
            else
            {
                Color shirt = ShirtPalette[1 + (i % (ShirtPalette.Length - 1))];
                Color skin = SkinPalette[i % SkinPalette.Length];
                npc = BuildStylizedStudent($"Student_NPC_{i + 1:00}", shirt, skin, (i % 2) == 0);
                npc.transform.SetParent(npcRoot.transform, false);
                npc.transform.position = spots[i];
                npc.transform.rotation = Quaternion.Euler(0f, (i * 53) % 360, 0f);
                float hScale = 0.96f + (i % 3) * 0.03f;
                npc.transform.localScale = Vector3.one * hScale;
            }

            CampusNPCWander wander = npc.AddComponent<CampusNPCWander>();
            wander.homeCenter = spots[i];
            wander.wanderRadius = 14f;
            wander.walkSpeed = 1.9f + (i % 3) * 0.35f;
        }

        Selection.activeGameObject = player;
        string sourceMsg = usingImportedPack
            ? $"• Set imported '{prefabs[0].name}' as your 3rd-person Playable Character!"
            : "• Built a stylized 3rd-person Playable Student Character (with walk animations)!\n  (Tip: If you import a Character Pack later, click this menu again to swap it in!)";

        SetupWholeGame.ShowDialog(
            "3rd-Person Player & NPCs Ready!",
            $"{sourceMsg}\n" +
            $"• Spawned {spots.Length} strolling Campus NPCs!\n\n" +
            "Press Ctrl+S to save, then hit PLAY (WASD + drag mouse to orbit + Space jump)!",
            "Awesome!"
        );
    }

    private static GameObject BuildStylizedStudent(string name, Color shirtColor, Color skinColor, bool withBackpack)
    {
        GameObject root = new GameObject(name);

        Material shirtMat = MakeURPMaterial(shirtColor, 0.25f);
        Material pantsMat = MakeURPMaterial(new Color(0.14f, 0.17f, 0.24f), 0.2f);
        Material skinMat  = MakeURPMaterial(skinColor, 0.35f);
        Material hairMat  = MakeURPMaterial(new Color(0.10f, 0.08f, 0.07f), 0.2f);
        Material shoeMat  = MakeURPMaterial(new Color(0.92f, 0.92f, 0.94f), 0.3f);
        Material packMat  = MakeURPMaterial(new Color(0.18f, 0.20f, 0.22f), 0.25f);

        // Torso
        CreatePart("Torso", PrimitiveType.Cube, root.transform, new Vector3(0f, 1.07f, 0f), new Vector3(0.42f, 0.56f, 0.24f), shirtMat);

        // Head + Hair + Eyes
        CreatePart("Head", PrimitiveType.Sphere, root.transform, new Vector3(0f, 1.54f, 0f), new Vector3(0.30f, 0.32f, 0.30f), skinMat);
        CreatePart("Hair", PrimitiveType.Sphere, root.transform, new Vector3(0f, 1.60f, -0.02f), new Vector3(0.315f, 0.24f, 0.315f), hairMat);
        CreatePart("EyeL", PrimitiveType.Sphere, root.transform, new Vector3(-0.06f, 1.55f, 0.135f), new Vector3(0.045f, 0.045f, 0.03f), hairMat);
        CreatePart("EyeR", PrimitiveType.Sphere, root.transform, new Vector3(0.06f, 1.55f, 0.135f), new Vector3(0.045f, 0.045f, 0.03f), hairMat);

        // Backpack
        if (withBackpack)
            CreatePart("Backpack", PrimitiveType.Cube, root.transform, new Vector3(0f, 1.10f, -0.17f), new Vector3(0.30f, 0.38f, 0.14f), packMat);

        // Pivoted Arms & Legs for procedural walking swing
        Transform leftArmPivot  = CreateLimbPivot("LeftArmPivot",  root.transform, new Vector3(-0.29f, 1.30f, 0f), new Vector3(0f, -0.22f, 0f), new Vector3(0.13f, 0.48f, 0.13f), shirtMat);
        Transform rightArmPivot = CreateLimbPivot("RightArmPivot", root.transform, new Vector3( 0.29f, 1.30f, 0f), new Vector3(0f, -0.22f, 0f), new Vector3(0.13f, 0.48f, 0.13f), shirtMat);
        Transform leftLegPivot  = CreateLimbPivot("LeftLegPivot",  root.transform, new Vector3(-0.11f, 0.78f, 0f), new Vector3(0f, -0.36f, 0f), new Vector3(0.16f, 0.70f, 0.16f), pantsMat);
        Transform rightLegPivot = CreateLimbPivot("RightLegPivot", root.transform, new Vector3( 0.11f, 0.78f, 0f), new Vector3(0f, -0.36f, 0f), new Vector3(0.16f, 0.70f, 0.16f), pantsMat);

        // Shoes attached to leg pivots
        CreatePart("LeftShoe",  PrimitiveType.Cube, leftLegPivot,  new Vector3(0f, -0.73f, 0.04f), new Vector3(0.17f, 0.10f, 0.24f), shoeMat);
        CreatePart("RightShoe", PrimitiveType.Cube, rightLegPivot, new Vector3(0f, -0.73f, 0.04f), new Vector3(0.17f, 0.10f, 0.24f), shoeMat);

        CampusProceduralLimbs limbs = root.AddComponent<CampusProceduralLimbs>();
        limbs.leftArm = leftArmPivot;
        limbs.rightArm = rightArmPivot;
        limbs.leftLeg = leftLegPivot;
        limbs.rightLeg = rightLegPivot;

        return root;
    }

    private static Transform CreateLimbPivot(string name, Transform parent, Vector3 pivotLocalPos, Vector3 meshOffset, Vector3 meshScale, Material mat)
    {
        GameObject pivot = new GameObject(name);
        pivot.transform.SetParent(parent, false);
        pivot.transform.localPosition = pivotLocalPos;
        CreatePart(name + "_Mesh", PrimitiveType.Cube, pivot.transform, meshOffset, meshScale, mat);
        return pivot.transform;
    }

    private static void CreatePart(string name, PrimitiveType type, Transform parent, Vector3 localPos, Vector3 localScale, Material mat)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name;
        Collider col = part.GetComponent<Collider>();
        if (col != null) Object.DestroyImmediate(col);
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPos;
        part.transform.localScale = localScale;
        Renderer r = part.GetComponent<Renderer>();
        if (r != null) r.sharedMaterial = mat;
    }

    private static Material MakeURPMaterial(Color color, float smoothness)
    {
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLit == null) urpLit = Shader.Find("Standard");
        Material m = new Material(urpLit);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
        if (m.HasProperty("_Color")) m.SetColor("_Color", color);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);
        return m;
    }

    private static List<GameObject> FindCharacterPrefabs()
    {
        var list = new List<GameObject>();
        string[] guids = AssetDatabase.FindAssets("t:Prefab");
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            string low = path.ToLowerInvariant();
            if (low.Contains("tutorialinfo") || low.Contains("alp_assets") || low.Contains("packages/") ||
                low.Contains("models/sanskar") || low.Contains("fps_") || low.Contains("hdrp") ||
                low.Contains("urp") || low.Contains("greybox") || low.Contains("environment") ||
                low.Contains("armature") || low.Contains("starterassets"))
                continue;

            if (low.Contains("char") || low.Contains("human") || low.Contains("people") ||
                low.Contains("person") || low.Contains("student") || low.Contains("npc") ||
                low.Contains("male") || low.Contains("female") || low.Contains("hero") ||
                low.Contains("citizen") || low.Contains("worker") || low.Contains("surviv"))
            {
                GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (go != null && go.GetComponentInChildren<Renderer>(true) != null)
                    list.Add(go);
            }
        }
        return list;
    }

    private static RuntimeAnimatorController FindCharacterAnimatorController()
    {
        string[] guids = AssetDatabase.FindAssets("t:AnimatorController");
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            string low = path.ToLowerInvariant();
            if (low.Contains("starterassetsthirdperson") || low.Contains("thirdperson"))
                return AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(path);
        }
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!path.ToLowerInvariant().Contains("packages/"))
                return AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(path);
        }
        return null;
    }

    private static void EnsureAnimatorController(GameObject go, RuntimeAnimatorController ctrl)
    {
        if (ctrl == null) return;
        Animator anim = go.GetComponentInChildren<Animator>(true);
        if (anim != null)
        {
            if (anim.runtimeAnimatorController == null)
                anim.runtimeAnimatorController = ctrl;
            anim.applyRootMotion = false;
            anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        }
    }

    private static void StripExtraRuntimeComponents(GameObject go)
    {
        foreach (CharacterController cc in go.GetComponentsInChildren<CharacterController>(true))
            Object.DestroyImmediate(cc);
        foreach (Camera c in go.GetComponentsInChildren<Camera>(true))
            Object.DestroyImmediate(c);
        foreach (AudioListener al in go.GetComponentsInChildren<AudioListener>(true))
            Object.DestroyImmediate(al);
    }

    private static void NormalizeHeight(GameObject go, float targetH)
    {
        Renderer[] rs = go.GetComponentsInChildren<Renderer>(true);
        if (rs.Length == 0) return;
        Bounds b = rs[0].bounds;
        for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
        if (b.size.y > 0.2f)
        {
            float factor = targetH / b.size.y;
            go.transform.localScale *= factor;
        }
    }

    private static void ConvertCharacterMaterialsToURP(List<GameObject> prefabs)
    {
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLit == null) return;

        // 1. Convert all materials on character prefabs
        foreach (GameObject p in prefabs)
        {
            foreach (Renderer r in p.GetComponentsInChildren<Renderer>(true))
            {
                foreach (Material m in r.sharedMaterials)
                    ConvertMaterialToURP(m, urpLit);
            }
        }

        // 2. Also convert any remaining non-URP .mat files in Assets (fixes Survivalist, Cars, etc.)
        string[] matGuids = AssetDatabase.FindAssets("t:Material", new[] { "Assets" });
        foreach (string guid in matGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            string low = path.ToLowerInvariant();
            if (low.Contains("alp_assets") || low.Contains("assets/settings") || low.Contains("goldencampusskybox"))
                continue;
            Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
            ConvertMaterialToURP(m, urpLit);
        }

        AssetDatabase.SaveAssets();
    }

    private static void ConvertMaterialToURP(Material m, Shader urpLit)
    {
        if (m == null || m.shader == null) return;
        string sName = m.shader.name;
        if (sName.StartsWith("Universal Render Pipeline/") || sName.StartsWith("Shader Graphs/") || sName.StartsWith("Skybox/"))
            return;

        Texture mainTex = m.HasProperty("_MainTex") ? m.GetTexture("_MainTex") : null;
        Texture bumpTex = m.HasProperty("_BumpMap") ? m.GetTexture("_BumpMap") : null;
        Color col = m.HasProperty("_Color") ? m.GetColor("_Color") : Color.white;

        m.shader = urpLit;
        if (mainTex != null && m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", mainTex);
        if (bumpTex != null && m.HasProperty("_BumpMap"))
        {
            m.SetTexture("_BumpMap", bumpTex);
            m.EnableKeyword("_NORMALMAP");
        }
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", col);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.35f);
        EditorUtility.SetDirty(m);
    }
}
