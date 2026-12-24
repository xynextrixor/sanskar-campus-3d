using UnityEngine;
using UnityEditor;

/// <summary>
/// One-click Intro Cutscene Setup for Sanskar Campus!
/// Menu: Tools -> Sanskar Campus -> Add Intro Cutscene (Main Gate)
/// </summary>
public static class SetupCampusCutscene
{
    [MenuItem("Tools/Sanskar Campus/Add Intro Cutscene (Main Gate)")]
    public static void AddCutscene()
    {
        GameObject old = GameObject.Find("Campus_Intro_Cutscene");
        if (old != null) Object.DestroyImmediate(old);

        Transform gateTf = FindMainGateTransform();
        Vector3 gatePos = gateTf != null ? gateTf.position : new Vector3(-94f, 0f, -76f);
        Vector3 gateFwd = gateTf != null ? gateTf.forward : Vector3.forward;
        Vector3 gateRight = gateTf != null ? gateTf.right : Vector3.right;
        gatePos.y = 0f;

        GameObject root = new GameObject("Campus_Intro_Cutscene");
        CampusGateCutscene cs = root.AddComponent<CampusGateCutscene>();
        cs.campusCenter = new Vector3(0f, 0f, 15f);
        cs.gatePos = gatePos;
        cs.gateForward = gateFwd.normalized;
        cs.gateRight = gateRight.normalized;
        cs.duration = 16.5f;
        cs.playOnStart = true;

        AssetDatabase.Refresh();
        cs.shot1Voiceover = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Cutscene/shot1_campus.wav");
        cs.shot2Voiceover = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Cutscene/shot2_gate.wav");
        cs.shot3Voiceover = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Cutscene/shot3_guard.wav");
        cs.shot4Voiceover = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Cutscene/shot4_player.wav");

        SetupWholeGame.ShowDialog(
            "Intro Cutscene Added!",
            "Added your 4-Shot Cinematic Intro Cutscene (16.5s)!\n\n" +
            "1. Full Campus aerial view\n" +
            "2. Main Entry Gate & Guards reveal\n" +
            "3. Player tries to enter -> Guards turn him away in Hindi\n" +
            "4. Player looks confused left & right -> Mission 1 starts!\n\n" +
            "Press Ctrl+S to save map2, then hit PLAY!",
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
}
