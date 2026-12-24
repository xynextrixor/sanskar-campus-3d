using UnityEngine;
using UnityEditor;

/// <summary>
/// Unlocks all campus buildings (clears Static flags, HideFlags, and Scene picking locks)
/// so they can be freely moved and rotated in the Scene view without any Static warning.
/// Menu: Tools -> Sanskar Campus -> Unlock All Buildings (Make Moveable)
/// </summary>
public static class UnlockCampusBuildings
{
    [MenuItem("Tools/Sanskar Campus/Unlock All Buildings (Make Moveable)")]
    public static void UnlockAll()
    {
        int count = 0;
        foreach (GameObject go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
        {
            if (go == null) continue;
            // Skip internal asset/hidden objects
            if ((go.hideFlags & HideFlags.HideInHierarchy) != 0) continue;

            bool changed = false;
            if (GameObjectUtility.GetStaticEditorFlags(go) != 0)
            {
                GameObjectUtility.SetStaticEditorFlags(go, 0);
                changed = true;
            }
            if (go.hideFlags != HideFlags.None)
            {
                go.hideFlags = HideFlags.None;
                changed = true;
            }

            SceneVisibilityManager.instance.EnablePicking(go, true);
            if (changed) count++;
        }

        SetupWholeGame.ShowDialog(
            "Buildings Unlocked!",
            $"Cleared Static & lock flags on {count} objects!\n\n" +
            "Make sure you are NOT in Play Mode, press W, select a building in Hierarchy, and drag the Red/Blue arrows to move it.\n\n" +
            "Press Ctrl+S when done!",
            "Got It!"
        );
    }
}
