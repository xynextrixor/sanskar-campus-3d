using UnityEngine;
using UnityEditor;

/// <summary>
/// Places or toggles the Reference Blueprint Image flat on the ground in Unity Top View
/// so you can align every building, road, and roundabout 1:1 with your drawing!
/// </summary>
public static class BlueprintGuideTool
{
    [MenuItem("Tools/Sanskar Campus/Toggle Blueprint Guide (Top View)")]
    public static void ToggleGuide()
    {
        GameObject existing = GameObject.Find("Campus_Blueprint_Guide");
        if (existing != null)
        {
            existing.SetActive(!existing.activeSelf);
            SceneView.RepaintAll();
            return;
        }

        Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/Sanskar_Blueprint_Reference.png");
        if (tex == null)
        {
            EditorUtility.DisplayDialog("Blueprint Missing", "Could not find Assets/Textures/Sanskar_Blueprint_Reference.png", "OK");
            return;
        }

        GameObject guide = GameObject.CreatePrimitive(PrimitiveType.Quad);
        guide.name = "Campus_Blueprint_Guide";
        Collider c = guide.GetComponent<Collider>();
        if (c != null) Object.DestroyImmediate(c);

        // Lay flat on ground just above grass (y = 0.03) and rotated to match campus North (-Z)
        guide.transform.position = new Vector3(0f, 0.03f, 18f);
        guide.transform.rotation = Quaternion.Euler(90f, 180f, 0f);
        guide.transform.localScale = new Vector3(340f, 240f, 1f);

        Shader urpUnlit = Shader.Find("Universal Render Pipeline/Unlit");
        if (urpUnlit == null) urpUnlit = Shader.Find("Unlit/Texture");
        Material m = new Material(urpUnlit);
        if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", tex);
        if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", tex);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", new Color(1f, 1f, 1f, 0.85f));
        guide.GetComponent<Renderer>().sharedMaterial = m;

        Selection.activeGameObject = guide;
        SceneView.RepaintAll();
    }
}
