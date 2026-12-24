using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

/// <summary>
/// Single 1-Click Master Setup for the entire Sanskar Campus 3D Game!
/// Menu:  Tools -> Sanskar Campus -> Setup Whole Game (1-Click)
/// </summary>
public static class SetupWholeGame
{
    public static bool Quiet = false;

    public static void ShowDialog(string title, string message, string ok)
    {
        if (!Quiet)
            EditorUtility.DisplayDialog(title, message, ok);
    }

    [MenuItem("Tools/Sanskar Campus/Create Fresh Golden-Hour Campus (1-Click)")]
    public static void CreateFresh()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;
        EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        RunAll();
    }

    [MenuItem("Tools/Sanskar Campus/Setup Whole Game (1-Click)")]
    public static void RunAll()
    {
        Quiet = true;
        try
        {
            // 1. Import Campus GLB if not yet in scene
            if (GameObject.Find("SanskarCampus_Root") == null)
                SetupSanskarCampus.RunSetup();

            // 2. Golden URP Graphics, SSAO, Shadows, Ground & Safety Collider
            UpgradeCampusGraphics.UpgradeAll();

            // 3. 3D Normal Maps, Ground, Roads, Curbs & Streetlights
            EnhanceCampus3D.Enhance();

            // 3b. Real Sanskar Educational Group Entry Gate (Arch, Courses Banner, Billboards, Fence & Guard Booth)
            SetupCampusGate.Setup();

            // 4. Real Oak Trees (zero pink)
            ReplaceCampusTrees.PlaceTrees();

            // 5. 3D Grass across Lawns
            SetupCampusGrass.AddGrass();

            // 6. Parked & Moving Low-Poly Cars
            SetupCampusCars.Setup();

            // 7. Enterable Buildings with Free Wood Door Pack + Lit Interiors
            SetupCampusDoorsAndInteriors.Setup();

            // 8. 3rd-Person Survivalist Playable Character + 18 Animated NPCs (zero pink)
            SetupCampusCharacters.Setup();
        }
        finally
        {
            Quiet = false;
        }

        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog(
            "Sanskar Campus Game Ready!",
            "Everything has been set up in 1 click:\n\n" +
            "• Campus Map + 3D Curbs, Streetlights & Main Gate Arch\n" +
            "• Golden URP Sky, Shadows, Post-FX & 3D Surface Normals\n" +
            "• Real Oak Trees & 540 Lawn Grass Clumps\n" +
            "• Low-Poly Cars on Roads & Parking Lots\n" +
            "• Enterable Buildings with Interactive Wood Doors & Lit Interiors\n" +
            "• 3rd-Person Survivalist Player + 18 Animated NPCs\n\n" +
            "Press Ctrl+S to save, then hit PLAY (WASD + Shift + Space + Drag Mouse)!",
            "Play Now!"
        );
    }
}
