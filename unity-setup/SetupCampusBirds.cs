using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

/// <summary>
/// One-click Flying Birds in the Sky for Sanskar Campus!
/// Menu:  Tools -> Sanskar Campus -> Add Flying Birds in the Sky
/// Uses any imported Bird Asset prefabs if present, OR builds stylized soaring 3D birds!
/// </summary>
public static class SetupCampusBirds
{
    [MenuItem("Tools/Sanskar Campus/Add Flying Birds in the Sky")]
    public static void AddBirds()
    {
        GameObject oldRoot = GameObject.Find("Campus_Flying_Birds");
        if (oldRoot != null) Object.DestroyImmediate(oldRoot);
        GameObject birdsRoot = new GameObject("Campus_Flying_Birds");

        List<GameObject> importedBirds = FindImportedBirdPrefabs();
        bool useImported = importedBirds.Count > 0;

        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        Material bodyDark = MakeMat(urpLit, new Color(0.18f, 0.17f, 0.19f));
        Material bodyWhite = MakeMat(urpLit, new Color(0.92f, 0.90f, 0.86f));
        Material beakMat = MakeMat(urpLit, new Color(0.92f, 0.64f, 0.18f));

        Vector3[] flockCenters =
        {
            new Vector3(-35f, 0f, -15f), // Central Lawn & Boulevard
            new Vector3(38f,  0f,  45f), // SCET & Architecture
            new Vector3(-60f, 0f,  55f), // Cricket Ground & Hostels
            new Vector3(-65f, 0f, -75f)  // Main Gate & NH-24 Sky
        };

        int totalBirds = 28;
        System.Random rng = new System.Random(108);

        for (int i = 0; i < totalBirds; i++)
        {
            Vector3 center = flockCenters[i % flockCenters.Length];
            GameObject bird;
            CampusFlyingBird fly;

            if (useImported)
            {
                GameObject p = importedBirds[i % importedBirds.Count];
                bird = (GameObject)PrefabUtility.InstantiatePrefab(p, birdsRoot.transform);
                bird.name = $"SkyBird_{i + 1:00}";
                FixURPMaterials(bird, urpLit);
                Animator anim = bird.GetComponentInChildren<Animator>(true);
                if (anim != null)
                {
                    anim.applyRootMotion = false;
                    anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                    anim.speed = 0.85f + (float)rng.NextDouble() * 0.40f;
                }
                fly = bird.GetComponent<CampusFlyingBird>();
                if (fly == null) fly = bird.AddComponent<CampusFlyingBird>();
            }
            else
            {
                Material mat = (i % 3 == 0) ? bodyWhite : bodyDark;
                bird = BuildBird($"SkyBird_{i + 1:00}", mat, beakMat);
                bird.transform.SetParent(birdsRoot.transform, false);
                fly = bird.GetComponent<CampusFlyingBird>();
            }
            fly.orbitCenter = center + new Vector3(
                Mathf.Lerp(-10f, 10f, (float)rng.NextDouble()),
                0f,
                Mathf.Lerp(-10f, 10f, (float)rng.NextDouble())
            );
            fly.radiusX = 22f + (float)rng.NextDouble() * 28f;
            fly.radiusZ = 18f + (float)rng.NextDouble() * 24f;
            fly.baseHeight = 8f + (float)rng.NextDouble() * 10f;
            fly.angularSpeed = ((i % 2 == 0) ? 1f : -1f) * (0.16f + (float)rng.NextDouble() * 0.16f);
            fly.phaseOffset = (float)rng.NextDouble() * Mathf.PI * 2f;
            fly.flapSpeed = 6.5f + (float)rng.NextDouble() * 3.5f;
            fly.flapAngle = 30f + (float)rng.NextDouble() * 14f;

            float targetSize = 1.6f + (float)rng.NextDouble() * 0.8f;
            NormalizeBirdScale(bird, targetSize);
            bird.transform.position = new Vector3(
                fly.orbitCenter.x + Mathf.Cos(fly.phaseOffset) * fly.radiusX,
                fly.baseHeight,
                fly.orbitCenter.z + Mathf.Sin(fly.phaseOffset) * fly.radiusZ
            );
        }

        SetupWholeGame.ShowDialog(
            "Flying Birds Added!",
            $"Added {totalBirds} soaring 3D birds across 4 flocks in the sky!\n\n" +
            "Press Ctrl+S to save, then hit PLAY to watch them fly and glide!",
            "Awesome!"
        );
    }

    private static GameObject BuildBird(string name, Material bodyMat, Material beakMat)
    {
        GameObject root = new GameObject(name);

        // Sleek body + tail
        CreatePart("Body", PrimitiveType.Sphere, root.transform, Vector3.zero, new Vector3(0.28f, 0.22f, 0.72f), bodyMat);
        CreatePart("Tail", PrimitiveType.Cube, root.transform, new Vector3(0f, 0.02f, -0.45f), new Vector3(0.32f, 0.04f, 0.34f), bodyMat);
        CreatePart("Beak", PrimitiveType.Cube, root.transform, new Vector3(0f, 0.02f, 0.42f), new Vector3(0.06f, 0.05f, 0.18f), beakMat);

        // Flapping Wing Pivots
        GameObject lw = new GameObject("LeftWing");
        lw.transform.SetParent(root.transform, false);
        lw.transform.localPosition = new Vector3(-0.12f, 0.05f, 0.04f);
        CreatePart("LeftWingInner", PrimitiveType.Cube, lw.transform, new Vector3(-0.38f, 0f, -0.02f), new Vector3(0.76f, 0.04f, 0.30f), bodyMat);
        CreatePart("LeftWingTip", PrimitiveType.Cube, lw.transform, new Vector3(-0.88f, 0.01f, -0.10f), new Vector3(0.40f, 0.03f, 0.18f), bodyMat);

        GameObject rw = new GameObject("RightWing");
        rw.transform.SetParent(root.transform, false);
        rw.transform.localPosition = new Vector3(0.12f, 0.05f, 0.04f);
        CreatePart("RightWingInner", PrimitiveType.Cube, rw.transform, new Vector3(0.38f, 0f, -0.02f), new Vector3(0.76f, 0.04f, 0.30f), bodyMat);
        CreatePart("RightWingTip", PrimitiveType.Cube, rw.transform, new Vector3(0.88f, 0.01f, -0.10f), new Vector3(0.40f, 0.03f, 0.18f), bodyMat);

        CampusFlyingBird fly = root.AddComponent<CampusFlyingBird>();
        fly.leftWing = lw.transform;
        fly.rightWing = rw.transform;
        return root;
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
        if (r != null)
        {
            r.sharedMaterial = mat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
    }

    private static List<GameObject> FindImportedBirdPrefabs()
    {
        var list = new List<GameObject>();

        // Prefer single-bird URP prefab from Zacxophone Birds pack if present
        string exactUrpBird = "Assets/Zacxophone/Birds/URP/Prefabs/01BirdPrefab.prefab";
        GameObject zacUrp = AssetDatabase.LoadAssetAtPath<GameObject>(exactUrpBird);
        if (zacUrp != null && zacUrp.GetComponentInChildren<Renderer>() != null)
        {
            list.Add(zacUrp);
            return list;
        }

        string[] keywords = { "bird", "pigeon", "eagle", "crow", "seagull", "sparrow", "raven", "hawk", "dove", "gull" };
        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" }))
        {
            string p = AssetDatabase.GUIDToAssetPath(guid);
            string low = p.ToLowerInvariant();
            if (low.Contains("tutorialinfo") || low.Contains("survivalist")) continue;
            if (low.Contains("/hdrp/") || low.Contains("/built-in/")) continue;
            foreach (string kw in keywords)
            {
                if (low.Contains(kw))
                {
                    GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(p);
                    if (go != null && go.GetComponentInChildren<Renderer>() != null)
                    {
                        list.Add(go);
                        break;
                    }
                }
            }
        }
        return list;
    }

    private static void NormalizeBirdScale(GameObject bird, float targetMaxDim)
    {
        Renderer[] renderers = bird.GetComponentsInChildren<Renderer>(true);
        if (renderers == null || renderers.Length == 0)
        {
            bird.transform.localScale = Vector3.one * targetMaxDim;
            return;
        }
        Bounds b = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            b.Encapsulate(renderers[i].bounds);

        float maxDim = Mathf.Max(b.size.x, Mathf.Max(b.size.y, b.size.z));
        if (maxDim > 0.0001f)
        {
            float factor = Mathf.Clamp(targetMaxDim / maxDim, 0.25f, 15f);
            bird.transform.localScale *= factor;
        }
        else
        {
            bird.transform.localScale = Vector3.one * targetMaxDim;
        }
    }

    private static void FixURPMaterials(GameObject root, Shader urpLit)
    {
        foreach (Renderer r in root.GetComponentsInChildren<Renderer>(true))
        {
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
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

    private static Material MakeMat(Shader shader, Color col)
    {
        Material m = new Material(shader);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", col);
        if (m.HasProperty("_Color")) m.SetColor("_Color", col);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.25f);
        return m;
    }
}
