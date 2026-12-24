using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEngine.Rendering.Universal;

/// <summary>
/// One-click Live Top-Down Minimap HUD for Sanskar Campus!
/// Menu:  Tools -> Sanskar Campus -> Add Live Minimap HUD
/// </summary>
public static class SetupCampusMinimap
{
    [MenuItem("Tools/Sanskar Campus/Add Live Minimap HUD")]
    public static void AddMinimap()
    {
        // Clean up previous minimap objects
        GameObject oldCam = GameObject.Find("CampusMinimapCamera");
        if (oldCam != null) Object.DestroyImmediate(oldCam);
        GameObject oldHud = GameObject.Find("Campus_Minimap_HUD");
        if (oldHud != null) Object.DestroyImmediate(oldHud);

        // 1. Create / save RenderTexture asset so it persists across scene saves
        if (!AssetDatabase.IsValidFolder("Assets/Settings"))
            AssetDatabase.CreateFolder("Assets", "Settings");
        string rtPath = "Assets/Settings/CampusMinimapRT.renderTexture";
        RenderTexture rt = AssetDatabase.LoadAssetAtPath<RenderTexture>(rtPath);
        if (rt == null)
        {
            rt = new RenderTexture(512, 512, 16, RenderTextureFormat.ARGB32);
            rt.name = "CampusMinimapRT";
            rt.Create();
            AssetDatabase.CreateAsset(rt, rtPath);
        }

        // 2. Create Top-Down Orthographic Minimap Camera
        GameObject camGo = new GameObject("CampusMinimapCamera");
        camGo.transform.position = new Vector3(-74f, 140f, -58f);
        camGo.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        Camera mmCam = camGo.AddComponent<Camera>();
        mmCam.orthographic = true;
        mmCam.orthographicSize = 72f;
        mmCam.nearClipPlane = 5f;
        mmCam.farClipPlane = 300f;
        mmCam.targetTexture = rt;
        mmCam.depth = -10;
        var camData = mmCam.GetComponent<UniversalAdditionalCameraData>();
        if (camData != null) camData.renderPostProcessing = false;

        // 3. Create Screen-Space Overlay Canvas (Top-Right corner)
        GameObject canvasGo = new GameObject("Campus_Minimap_HUD");
        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 25;
        CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasGo.AddComponent<GraphicRaycaster>();

        // Outer gold/dark border frame
        GameObject frame = new GameObject("MinimapFrame");
        frame.transform.SetParent(canvasGo.transform, false);
        RectTransform frameRt = frame.AddComponent<RectTransform>();
        frameRt.anchorMin = new Vector2(1f, 1f);
        frameRt.anchorMax = new Vector2(1f, 1f);
        frameRt.pivot = new Vector2(1f, 1f);
        frameRt.anchoredPosition = new Vector2(-24f, -24f);
        frameRt.sizeDelta = new Vector2(184f, 184f);
        Image borderImg = frame.AddComponent<Image>();
        borderImg.color = new Color(0.86f, 0.68f, 0.34f, 0.92f);

        // Inner dark background + RawImage feed
        GameObject mapView = new GameObject("MinimapFeed");
        mapView.transform.SetParent(frame.transform, false);
        RectTransform mvRt = mapView.AddComponent<RectTransform>();
        mvRt.anchorMin = Vector2.zero;
        mvRt.anchorMax = Vector2.one;
        mvRt.offsetMin = new Vector2(4f, 4f);
        mvRt.offsetMax = new Vector2(-4f, -4f);
        RawImage raw = mapView.AddComponent<RawImage>();
        raw.texture = rt;

        // Centered Player Arrow
        GameObject arrowGo = new GameObject("PlayerArrow");
        arrowGo.transform.SetParent(mapView.transform, false);
        RectTransform arrowRt = arrowGo.AddComponent<RectTransform>();
        arrowRt.anchorMin = new Vector2(0.5f, 0.5f);
        arrowRt.anchorMax = new Vector2(0.5f, 0.5f);
        arrowRt.sizeDelta = new Vector2(14f, 18f);
        Image arrowImg = arrowGo.AddComponent<Image>();
        arrowImg.color = new Color(0.95f, 0.22f, 0.20f, 1f);

        // North "N" badge at top-center
        GameObject nGo = new GameObject("NorthBadge");
        nGo.transform.SetParent(frame.transform, false);
        RectTransform nRt = nGo.AddComponent<RectTransform>();
        nRt.anchorMin = new Vector2(0.5f, 1f);
        nRt.anchorMax = new Vector2(0.5f, 1f);
        nRt.anchoredPosition = new Vector2(0f, -12f);
        nRt.sizeDelta = new Vector2(24f, 20f);
        Text nTxt = nGo.AddComponent<Text>();
        nTxt.text = "N";
        nTxt.alignment = TextAnchor.MiddleCenter;
        nTxt.fontSize = 14;
        nTxt.fontStyle = FontStyle.Bold;
        nTxt.color = new Color(1f, 0.92f, 0.70f, 1f);
        nTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // Hint "[M] Map" at bottom-center
        GameObject hintGo = new GameObject("MapHint");
        hintGo.transform.SetParent(frame.transform, false);
        RectTransform hRt = hintGo.AddComponent<RectTransform>();
        hRt.anchorMin = new Vector2(0.5f, 0f);
        hRt.anchorMax = new Vector2(0.5f, 0f);
        hRt.anchoredPosition = new Vector2(0f, 11f);
        hRt.sizeDelta = new Vector2(100f, 18f);
        Text hTxt = hintGo.AddComponent<Text>();
        hTxt.text = "[M] Zoom";
        hTxt.alignment = TextAnchor.MiddleCenter;
        hTxt.fontSize = 11;
        hTxt.color = new Color(1f, 0.96f, 0.88f, 0.9f);
        hTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // Hook runtime controller
        CampusMinimapHUD hud = canvasGo.AddComponent<CampusMinimapHUD>();
        hud.minimapCamera = mmCam;
        hud.playerArrow = arrowRt;
        hud.frameRect = frameRt;

        AssetDatabase.SaveAssets();
        SetupWholeGame.ShowDialog(
            "Live Minimap HUD Added!",
            "Added a live top-down Minimap in the top-right corner!\n\n" +
            "• Follows your player in real time\n" +
            "• Press [M] while playing to zoom/expand the map\n\n" +
            "Press Ctrl+S to save, then hit PLAY!",
            "Awesome!"
        );
    }
}
