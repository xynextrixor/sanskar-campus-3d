using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

/// <summary>
/// One-click, non-destructive Wall Texture Fix for Brick Boundary Walls & Building Facades!
/// Menu:  Tools -> Sanskar Campus -> Fix Wall Textures (Brick & Buildings)
/// </summary>
public static class FixWallTexturesTool
{
    [MenuItem("Tools/Sanskar Campus/Fix Wall Textures (Brick & Buildings)")]
    public static void FixWalls()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Textures"))
            AssetDatabase.CreateFolder("Assets", "Textures");

        Texture2D brickAlbedo = GetOrCreateBrickAlbedo("Assets/Textures/Campus_Brick_Albedo.png");
        Texture2D brickNormal = GetOrCreateBrickNormal("Assets/Textures/Campus_Brick_Normal.png");

        int fixedWalls = 0;
        int fixedBuildings = 0;
        HashSet<Material> seenMats = new HashSet<Material>();

        // 1. Fix Brick Boundary Walls & Gate Pillars (in Sanskar_Real_EntryGate or anywhere in scene)
        foreach (Renderer r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
        {
            string n = r.gameObject.name.ToLowerInvariant();
            bool isBoundaryBrick = n.Contains("brickwall") || n.Contains("boundary_wall") || n.Contains("compound_wall") ||
                                   (n.Contains("wall") && !n.Contains("banner") && !n.Contains("collider"));

            if (isBoundaryBrick)
            {
                Material m = r.sharedMaterial;
                if (m != null && !m.name.ToLowerInvariant().Contains("banner"))
                {
                    Material brickMat = new Material(m.shader);
                    brickMat.name = "Campus_BrickWall_URP";
                    if (brickMat.HasProperty("_BaseMap")) brickMat.SetTexture("_BaseMap", brickAlbedo);
                    if (brickMat.HasProperty("_MainTex")) brickMat.SetTexture("_MainTex", brickAlbedo);
                    if (brickMat.HasProperty("_BaseColor")) brickMat.SetColor("_BaseColor", Color.white);
                    if (brickMat.HasProperty("_BumpMap"))
                    {
                        brickMat.SetTexture("_BumpMap", brickNormal);
                        brickMat.EnableKeyword("_NORMALMAP");
                    }
                    if (brickMat.HasProperty("_BumpScale")) brickMat.SetFloat("_BumpScale", 0.9f);
                    if (brickMat.HasProperty("_Smoothness")) brickMat.SetFloat("_Smoothness", 0.14f);

                    // Scale UV tiling proportionally to wall length so bricks never stretch!
                    Vector3 s = r.transform.lossyScale;
                    float len = Mathf.Max(s.x, s.z);
                    float h = s.y;
                    Vector2 tiling = new Vector2(Mathf.Max(1f, len * 0.65f), Mathf.Max(1f, h * 0.85f));
                    if (brickMat.HasProperty("_BaseMap")) brickMat.SetTextureScale("_BaseMap", tiling);
                    if (brickMat.HasProperty("_BumpMap")) brickMat.SetTextureScale("_BumpMap", tiling);

                    r.sharedMaterial = brickMat;
                    fixedWalls++;
                }
            }
        }

        // 2. Sharpen & add subtle brick/plaster normal depth to SanskarCampus_Root building walls
        GameObject campus = GameObject.Find("SanskarCampus_Root");
        if (campus != null)
        {
            foreach (Renderer r in campus.GetComponentsInChildren<Renderer>(true))
            {
                string n = r.gameObject.name.ToLowerInvariant();
                if (n.Contains("road") || n.Contains("ground") || n.Contains("lawn") || n.Contains("grass") || n.Contains("glass"))
                    continue;

                foreach (Material m in r.sharedMaterials)
                {
                    if (m == null || !seenMats.Add(m)) continue;
                    if (m.HasProperty("_BaseMap"))
                    {
                        Texture tex = m.GetTexture("_BaseMap");
                        if (tex != null)
                        {
                            tex.anisoLevel = 16;
                            tex.filterMode = FilterMode.Trilinear;
                            tex.mipMapBias = -0.35f;
                        }
                    }
                    if (m.HasProperty("_BumpMap") && m.GetTexture("_BumpMap") == null)
                    {
                        m.SetTexture("_BumpMap", brickNormal);
                        if (m.HasProperty("_BumpScale")) m.SetFloat("_BumpScale", 0.28f);
                        m.EnableKeyword("_NORMALMAP");
                        fixedBuildings++;
                    }
                }
            }
        }

        AssetDatabase.SaveAssets();
        SetupWholeGame.ShowDialog(
            "Wall Textures Fixed!",
            $"• Applied crisp 3D Red Brick & Mortar textures to {fixedWalls} boundary/wall objects\n" +
            $"• Enhanced {fixedBuildings} building facade materials with crisp surface depth\n\n" +
            "Your map layout was NOT touched. Press Ctrl+S to save!",
            "Awesome!"
        );
    }

    private static Texture2D GetOrCreateBrickAlbedo(string assetPath)
    {
        Texture2D existing = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
        if (existing != null) return existing;

        int size = 512;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
        Color mortar = new Color(0.68f, 0.65f, 0.60f);
        int rows = 16;
        int cols = 8;
        int rowH = size / rows;
        int colW = size / cols;
        System.Random rng = new System.Random(77);

        // Precompute per-brick tint
        Color[,] tints = new Color[rows, cols];
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
            {
                float v = (float)rng.NextDouble();
                tints[r, c] = new Color(
                    0.56f + v * 0.16f,
                    0.22f + v * 0.09f,
                    0.15f + v * 0.06f
                );
            }

        for (int y = 0; y < size; y++)
        {
            int r = Mathf.Min(rows - 1, y / rowH);
            int localY = y % rowH;
            bool isMortarY = localY < 3;
            int offsetX = (r % 2 == 1) ? colW / 2 : 0;

            for (int x = 0; x < size; x++)
            {
                int sx = (x + offsetX) % size;
                int c = Mathf.Min(cols - 1, sx / colW);
                int localX = sx % colW;
                bool isMortarX = localX < 3;

                if (isMortarY || isMortarX)
                {
                    tex.SetPixel(x, y, mortar);
                }
                else
                {
                    float grain = (((x * 17 ^ y * 31) & 15) / 15f - 0.5f) * 0.05f;
                    Color b = tints[r, c];
                    tex.SetPixel(x, y, new Color(
                        Mathf.Clamp01(b.r + grain),
                        Mathf.Clamp01(b.g + grain * 0.6f),
                        Mathf.Clamp01(b.b + grain * 0.5f)
                    ));
                }
            }
        }
        tex.Apply();
        File.WriteAllBytes(assetPath, tex.EncodeToPNG());
        AssetDatabase.ImportAsset(assetPath);
        TextureImporter imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (imp != null)
        {
            imp.wrapMode = TextureWrapMode.Repeat;
            imp.anisoLevel = 16;
            imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
    }

    private static Texture2D GetOrCreateBrickNormal(string assetPath)
    {
        Texture2D existing = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
        if (existing != null) return existing;

        int size = 512;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
        int rows = 16;
        int cols = 8;
        int rowH = size / rows;
        int colW = size / cols;

        for (int y = 0; y < size; y++)
        {
            int r = Mathf.Min(rows - 1, y / rowH);
            int localY = y % rowH;
            int offsetX = (r % 2 == 1) ? colW / 2 : 0;

            for (int x = 0; x < size; x++)
            {
                int sx = (x + offsetX) % size;
                int localX = sx % colW;

                float nx = 0f, ny = 0f;
                if (localX == 3) nx = 0.65f;
                else if (localX == colW - 1) nx = -0.65f;
                if (localY == 3) ny = 0.65f;
                else if (localY == rowH - 1) ny = -0.65f;

                Vector3 n = new Vector3(nx, ny, 1f).normalized;
                tex.SetPixel(x, y, new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f));
            }
        }
        tex.Apply();
        File.WriteAllBytes(assetPath, tex.EncodeToPNG());
        AssetDatabase.ImportAsset(assetPath);
        TextureImporter imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (imp != null)
        {
            imp.textureType = TextureImporterType.NormalMap;
            imp.wrapMode = TextureWrapMode.Repeat;
            imp.anisoLevel = 16;
            imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
    }
}
