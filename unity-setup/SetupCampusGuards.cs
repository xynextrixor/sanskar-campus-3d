using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

/// <summary>
/// One-click Security Guards at the Main Entry Gate for Sanskar Campus!
/// Menu: Tools -> Sanskar Campus -> Add Guards at Main Entry Gate
/// </summary>
public static class SetupCampusGuards
{
    [MenuItem("Tools/Sanskar Campus/Add Guards at Main Entry Gate")]
    public static void AddGateGuards()
    {
        GameObject oldRoot = GameObject.Find("Campus_Gate_Guards");
        if (oldRoot != null) Object.DestroyImmediate(oldRoot);

        Transform gateTf = FindMainGateTransform();
        Vector3 gatePos = gateTf != null ? gateTf.position : new Vector3(-94f, 0f, -76f);
        Vector3 gateRight = gateTf != null ? gateTf.right : Vector3.right;
        Vector3 gateForward = gateTf != null ? gateTf.forward : Vector3.forward;
        gatePos.y = 0f;

        GameObject guardsRoot = new GameObject("Campus_Gate_Guards");
        List<GameObject> prefabs = FindGuardPrefabs();
        RuntimeAnimatorController animCtrl = FindCharacterAnimatorController();

        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        Material uniformMat = MakeMat(urpLit, new Color(0.10f, 0.16f, 0.34f)); // Navy security uniform
        Material pantsMat   = MakeMat(urpLit, new Color(0.08f, 0.09f, 0.12f)); // Dark trousers
        Material skinMat    = MakeMat(urpLit, new Color(0.76f, 0.56f, 0.42f));
        Material capBadge   = MakeMat(urpLit, new Color(0.90f, 0.72f, 0.20f)); // Gold badge

        // 4 Guard Posts around the Main Entry Gate
        Vector3[] localOffsets =
        {
            new Vector3(-5.8f, 0f, -2.8f), // Guard 1: Left Pillar (outer)
            new Vector3( 5.8f, 0f, -2.8f), // Guard 2: Right Pillar (outer)
            new Vector3(-9.2f, 0f,  1.6f), // Guard 3: Guard Cabin Officer
            new Vector3(-4.0f, 0f,  4.8f), // Guard 4: Inner Gate Patrol
        };

        string[] guardNames =
        {
            "GateGuard_LeftPillar",
            "GateGuard_RightPillar",
            "GateGuard_CabinOfficer",
            "GateGuard_Patrol"
        };

        for (int i = 0; i < localOffsets.Length; i++)
        {
            Vector3 worldPos = gatePos + gateRight * localOffsets[i].x + gateForward * localOffsets[i].z;
            worldPos.y = 0f;

            Vector3 lookDir = (i == 2) ? gateRight : -gateForward;
            GameObject guard = new GameObject(guardNames[i]);
            guard.transform.SetParent(guardsRoot.transform, false);
            guard.transform.position = worldPos;
            guard.transform.rotation = Quaternion.LookRotation(lookDir, Vector3.up);

            // Solid collider so player doesn't walk through guards
            CapsuleCollider col = guard.AddComponent<CapsuleCollider>();
            col.height = 1.8f;
            col.radius = 0.32f;
            col.center = new Vector3(0f, 0.9f, 0f);

            if (prefabs.Count > 0)
            {
                GameObject p = prefabs[i % prefabs.Count];
                GameObject model = (GameObject)PrefabUtility.InstantiatePrefab(p, guard.transform);
                model.name = "GuardModel";
                model.transform.localPosition = Vector3.zero;
                model.transform.localRotation = Quaternion.identity;
                FixURPMaterials(model, urpLit);
                StripExtraRuntimeComponents(model);
                EnsureAnimatorController(model, animCtrl);
                NormalizeHeight(model, 1.82f);
                AddSecurityCapAndBadge(guard.transform, uniformMat, capBadge);
            }
            else
            {
                BuildStylizedGuard(guard.transform, uniformMat, pantsMat, skinMat, capBadge);
            }

            CampusSecurityGuard script = guard.AddComponent<CampusSecurityGuard>();
            if (i == 3)
            {
                script.isPatrol = true;
                script.patrolStart = worldPos;
                script.patrolEnd = gatePos + gateRight * 4.0f + gateForward * 4.8f;
                script.patrolEnd.y = 0f;
                script.patrolSpeed = 1.25f;
            }
        }

        SetupWholeGame.ShowDialog(
            "Gate Guards Added!",
            "Added 4 Security Guards at your Main Entry Gate (2 pillar guards, 1 cabin officer, and 1 patrolling guard)!\n\n" +
            "Press Ctrl+S to save your scene, then hit PLAY!",
            "Awesome!"
        );
    }

    private static Transform FindMainGateTransform()
    {
        GameObject exact = GameObject.Find("Sanskar_Real_EntryGate");
        if (exact != null) return exact.transform;

        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
        {
            string low = t.name.ToLowerInvariant();
            if (low.Contains("entrygate") || low.Contains("main_gate") || low.Contains("maingate"))
                return t;
        }
        return null;
    }

    private static List<GameObject> FindGuardPrefabs()
    {
        var list = new List<GameObject>();
        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Survivalist" }))
        {
            string p = AssetDatabase.GUIDToAssetPath(guid);
            string low = p.ToLowerInvariant();
            if (low.Contains("fps_") || low.Contains("greybox") || low.Contains("hdrp") || low.Contains("urp.prefab") || low.Contains("playerarmature"))
                continue;
            GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(p);
            if (go != null && go.GetComponentInChildren<Renderer>() != null)
                list.Add(go);
        }
        return list;
    }

    private static RuntimeAnimatorController FindCharacterAnimatorController()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:RuntimeAnimatorController", new[] { "Assets" }))
        {
            string p = AssetDatabase.GUIDToAssetPath(guid);
            if (p.ToLowerInvariant().Contains("starter") || p.ToLowerInvariant().Contains("thirdperson") || p.ToLowerInvariant().Contains("character"))
            {
                var ctrl = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(p);
                if (ctrl != null) return ctrl;
            }
        }
        return null;
    }

    private static void AddSecurityCapAndBadge(Transform guardRoot, Material uniformMat, Material goldMat)
    {
        // Subtle security armband / cap accent above head height so guards stand out
        CreatePart("SecurityCap", PrimitiveType.Cylinder, guardRoot, new Vector3(0f, 1.80f, 0.02f), new Vector3(0.24f, 0.05f, 0.24f), uniformMat);
        CreatePart("CapVisor", PrimitiveType.Cube, guardRoot, new Vector3(0f, 1.77f, 0.13f), new Vector3(0.20f, 0.02f, 0.10f), uniformMat);
        CreatePart("CapBadge", PrimitiveType.Cube, guardRoot, new Vector3(0f, 1.81f, 0.12f), new Vector3(0.05f, 0.04f, 0.02f), goldMat);
    }

    private static void BuildStylizedGuard(Transform root, Material shirt, Material pants, Material skin, Material gold)
    {
        CreatePart("LeftLeg", PrimitiveType.Cube, root, new Vector3(-0.11f, 0.42f, 0f), new Vector3(0.16f, 0.84f, 0.18f), pants);
        CreatePart("RightLeg", PrimitiveType.Cube, root, new Vector3(0.11f, 0.42f, 0f), new Vector3(0.16f, 0.84f, 0.18f), pants);
        CreatePart("Torso", PrimitiveType.Cube, root, new Vector3(0f, 1.14f, 0f), new Vector3(0.42f, 0.58f, 0.24f), shirt);
        CreatePart("ChestBadge", PrimitiveType.Cube, root, new Vector3(0.11f, 1.24f, 0.13f), new Vector3(0.07f, 0.07f, 0.02f), gold);
        CreatePart("LeftArm", PrimitiveType.Cube, root, new Vector3(-0.29f, 1.12f, 0f), new Vector3(0.13f, 0.52f, 0.14f), shirt);
        CreatePart("RightArm", PrimitiveType.Cube, root, new Vector3(0.29f, 1.12f, 0f), new Vector3(0.13f, 0.52f, 0.14f), shirt);
        CreatePart("Head", PrimitiveType.Sphere, root, new Vector3(0f, 1.62f, 0f), new Vector3(0.26f, 0.28f, 0.26f), skin);
        AddSecurityCapAndBadge(root, shirt, gold);
    }

    private static void CreatePart(string name, PrimitiveType type, Transform parent, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        Collider c = go.GetComponent<Collider>();
        if (c != null) Object.DestroyImmediate(c);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        Renderer r = go.GetComponent<Renderer>();
        if (r != null) r.sharedMaterial = mat;
    }

    private static void FixURPMaterials(GameObject root, Shader urpLit)
    {
        foreach (Renderer r in root.GetComponentsInChildren<Renderer>(true))
        {
            foreach (Material m in r.sharedMaterials)
            {
                if (m == null) continue;
                string sName = m.shader != null ? m.shader.name : "";
                if (!sName.Contains("Universal Render Pipeline") && urpLit != null)
                {
                    Texture tex = m.HasProperty("_MainTex") ? m.GetTexture("_MainTex") : null;
                    Color col = m.HasProperty("_Color") ? m.GetColor("_Color") : Color.white;
                    m.shader = urpLit;
                    if (tex != null && m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", tex);
                    if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", col);
                }
            }
        }
    }

    private static void StripExtraRuntimeComponents(GameObject go)
    {
        foreach (Camera c in go.GetComponentsInChildren<Camera>(true)) Object.DestroyImmediate(c.gameObject);
        foreach (AudioListener al in go.GetComponentsInChildren<AudioListener>(true)) Object.DestroyImmediate(al);
        foreach (CharacterController cc in go.GetComponentsInChildren<CharacterController>(true)) Object.DestroyImmediate(cc);
        foreach (MonoBehaviour mb in go.GetComponentsInChildren<MonoBehaviour>(true))
        {
            if (mb == null) continue;
            string tn = mb.GetType().Name;
            if (tn.Contains("Controller") || tn.Contains("Input") || tn.Contains("Camera"))
                Object.DestroyImmediate(mb);
        }
    }

    private static void EnsureAnimatorController(GameObject model, RuntimeAnimatorController ctrl)
    {
        Animator anim = model.GetComponentInChildren<Animator>(true);
        if (anim == null) return;
        anim.applyRootMotion = false;
        if (anim.runtimeAnimatorController == null && ctrl != null)
            anim.runtimeAnimatorController = ctrl;
    }

    private static void NormalizeHeight(GameObject model, float targetHeight)
    {
        Renderer[] rs = model.GetComponentsInChildren<Renderer>(true);
        if (rs.Length == 0) return;
        Bounds b = rs[0].bounds;
        for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
        if (b.size.y > 0.05f)
        {
            float scale = Mathf.Clamp(targetHeight / b.size.y, 0.2f, 5f);
            model.transform.localScale *= scale;
        }
    }

    private static Material MakeMat(Shader shader, Color col)
    {
        Material m = new Material(shader);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", col);
        if (m.HasProperty("_Color")) m.SetColor("_Color", col);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.25f);
        return m;
    }
}
