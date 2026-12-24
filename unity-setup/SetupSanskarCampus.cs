using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;

/// <summary>
/// Drop this file into Assets/Editor/SetupSanskarCampus.cs inside your Unity 6 (URP) project!
/// Then click top menu:  Tools -> Sanskar Campus -> Auto-Setup Campus
///
/// Automatically configures:
///   - Realistic daylight sun, soft shadows, fog & ambient lighting
///   - Mesh colliders on all ground, roads, and buildings
///   - Spawns your exported sanskar-campus.glb at real-world 1:1 meter scale
///   - Drops in a ready-to-walk Player with PC (WASD) + Mobile support!
/// </summary>
public static class SetupSanskarCampus
{
    public static void RunSetup()
    {
        // 1. Find the exported campus model (supports glTFast / UnityGLTF / FBX)
        string modelPath = "Assets/Models/sanskar-campus.glb";
        GameObject campusPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
        if (campusPrefab == null)
        {
            string[] guids = AssetDatabase.FindAssets("sanskar-campus");
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (path.EndsWith(".glb") || path.EndsWith(".gltf") || path.EndsWith(".fbx"))
                {
                    modelPath = path;
                    campusPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                    if (campusPrefab == null)
                    {
                        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                        campusPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                    }
                    if (campusPrefab == null)
                    {
                        foreach (Object sub in AssetDatabase.LoadAllAssetsAtPath(path))
                        {
                            if (sub is GameObject go && go.transform.parent == null) { campusPrefab = go; break; }
                        }
                    }
                    if (campusPrefab != null) break;
                }
            }
        }

        if (campusPrefab == null)
        {
            Debug.LogError("[Sanskar Campus] Could not load 'Assets/Models/sanskar-campus.glb'. Ensure glTFast (com.unity.cloud.gltfast) is installed.");
            SetupWholeGame.ShowDialog(
                "Campus Model Not Found",
                "Please drag 'sanskar-campus.glb' into Assets/Models/ first (and install 'glTFast' via Package Manager: com.unity.cloud.gltfast), then click Auto-Setup again!",
                "OK"
            );
            return;
        }

        // 2. Spawn campus cleanly at world origin
        GameObject existing = GameObject.Find("SanskarCampus_Root");
        if (existing != null) Object.DestroyImmediate(existing);

        GameObject campus = PrefabUtility.InstantiatePrefab(campusPrefab) as GameObject;
        if (campus == null) campus = Object.Instantiate(campusPrefab);
        campus.name = "SanskarCampus_Root";
        campus.transform.position = Vector3.zero;
        campus.SetActive(true);

        // 3. Add MeshColliders to solid static meshes so the player walks smoothly on roads & hits walls
        int colliderCount = 0;
        foreach (MeshFilter mf in campus.GetComponentsInChildren<MeshFilter>())
        {
            if (mf.sharedMesh == null) continue;
            string n = mf.gameObject.name.ToLowerInvariant();
            if (n.Contains("shadow") || n.Contains("spray")) continue;
            if (mf.gameObject.GetComponent<Collider>() == null)
            {
                MeshCollider mc = mf.gameObject.AddComponent<MeshCollider>();
                mc.sharedMesh = mf.sharedMesh;
                colliderCount++;
            }
            mf.gameObject.isStatic = true;
        }

        // 4. Realistic sunlit URP Directional Sun + Shadows + Atmospheric Fog
        Light sun = Object.FindFirstObjectByType<Light>();
        if (sun == null)
        {
            GameObject sunGo = new GameObject("Sun Light");
            sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
        }
        sun.color = new Color(1.0f, 0.96f, 0.88f);
        sun.intensity = 2.2f;
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = 0.82f;
        sun.transform.rotation = Quaternion.Euler(48f, -38f, 0f);

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = new Color(0.78f, 0.87f, 0.94f);
        RenderSettings.fogDensity = 0.0018f;
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.68f, 0.82f, 0.96f);
        RenderSettings.ambientEquatorColor = new Color(0.78f, 0.76f, 0.70f);
        RenderSettings.ambientGroundColor = new Color(0.32f, 0.38f, 0.26f);

        // 5. Add a Realtime Reflection Probe over Central Roundabout so glass/cars shine
        if (GameObject.Find("CampusReflectionProbe") == null)
        {
            GameObject probeGo = new GameObject("CampusReflectionProbe");
            probeGo.transform.position = new Vector3(0f, 18f, 0f);
            ReflectionProbe probe = probeGo.AddComponent<ReflectionProbe>();
            probe.size = new Vector3(360f, 120f, 360f);
            probe.mode = ReflectionProbeMode.Realtime;
            probe.refreshMode = ReflectionProbeRefreshMode.OnAwake;
            probe.resolution = 512;
        }

        // 6. Spawn ready-to-play Player Controller at Roundabout 1 looking down Main Boulevard
        GameObject oldPlayer = GameObject.Find("CampusPlayer");
        if (oldPlayer != null) Object.DestroyImmediate(oldPlayer);

        GameObject player = new GameObject("CampusPlayer");
        player.transform.position = new Vector3(-72f, 2.0f, 0f);
        player.transform.rotation = Quaternion.Euler(0f, 90f, 0f);

        CharacterController cc = player.AddComponent<CharacterController>();
        cc.height = 1.8f;
        cc.radius = 0.42f;
        cc.center = new Vector3(0f, 0.9f, 0f);

        CampusPlayerController ctrl = player.AddComponent<CampusPlayerController>();

        Camera mainCam = Camera.main;
        if (mainCam == null)
        {
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            mainCam = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
        }
        mainCam.transform.SetParent(player.transform);
        mainCam.transform.localPosition = new Vector3(0f, 1.65f, 0f);
        mainCam.transform.localRotation = Quaternion.identity;
        mainCam.nearClipPlane = 0.2f;
        mainCam.farClipPlane = 1200f;
        ctrl.playerCamera = mainCam.transform;

        Selection.activeGameObject = player;
        SetupWholeGame.ShowDialog(
            "Sanskar Campus Ready!",
            $"Setup complete!\n\n- Added {colliderCount} colliders\n- Configured sunlit lighting, fog & Reflection Probe\n- Spawned CampusPlayer at Roundabout 1\n\nPress PLAY (▶) to walk your college in Unity!",
            "Awesome!"
        );
    }
}
