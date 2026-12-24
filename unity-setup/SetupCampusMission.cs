using UnityEngine;
using UnityEditor;

/// <summary>
/// One-click Mission 1 ("No ID, No Entry") Setup for Sanskar Campus!
/// Menu: Tools -> Sanskar Campus -> Add First Mission (Gate ID Card)
/// Does NOT modify your map geometry.
/// </summary>
public static class SetupCampusMission
{
    [MenuItem("Tools/Sanskar Campus/Add First Mission (Gate ID Card)")]
    public static void AddFirstMission()
    {
        GameObject old = GameObject.Find("Campus_Mission_System");
        if (old != null) Object.DestroyImmediate(old);

        Transform gateTf = FindMainGateTransform();
        Vector3 gatePos = gateTf != null ? gateTf.position : new Vector3(-94f, 0f, -76f);
        Vector3 gateFwd = gateTf != null ? gateTf.forward : Vector3.forward;
        Vector3 gateRight = gateTf != null ? gateTf.right : Vector3.right;
        gatePos.y = 0f;

        GameObject root = new GameObject("Campus_Mission_System");
        CampusMissionManager mgr = root.AddComponent<CampusMissionManager>();
        mgr.gatePos = gatePos;
        mgr.gateForward = gateFwd.normalized;
        mgr.gateRight = gateRight.normalized;
        mgr.npcPrefabs = FindOutsideNPCPrefabs();

        // Place player just outside the Main Entry Gate facing the entrance
        GameObject player = GameObject.Find("CampusPlayer");
        if (player != null)
        {
            CharacterController cc = player.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            player.transform.position = gatePos - mgr.gateForward * 14f + Vector3.up * 0.2f;
            player.transform.rotation = Quaternion.LookRotation(mgr.gateForward, Vector3.up);
            if (cc != null) cc.enabled = true;
        }

        SetupWholeGame.ShowDialog(
            "Mission 1 Added!",
            "Added 'MISSION 1: NO ID, NO ENTRY'!\n\n" +
            "1. Walk to the Main Gate -> Guards chase you out (no ID card).\n" +
            "2. Knock out an outside NPC ([F] or Left-Click) and grab their ID Card.\n" +
            "3. Walk back through the Main Gate to pass Mission 1!\n\n" +
            "Press Ctrl+S to save map2, then hit PLAY!",
            "Let's Play!"
        );
    }

    private static GameObject[] FindOutsideNPCPrefabs()
    {
        var list = new System.Collections.Generic.List<GameObject>();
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
        return list.ToArray();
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
}
