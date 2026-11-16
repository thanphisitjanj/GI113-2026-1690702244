// วางไฟล์นี้ที่ Assets/Editor/LostParcelSetup.cs
// วางรูปพื้นหลังที่ Assets/Art/city_bg.jpg
// แล้วกดเมนู  Lost Parcel > Build Level 1 Scene
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

public static class LostParcelSetup
{
    const string BgPath   = "Assets/Art/city_bg.jpg";
    const string TexPath  = "Assets/Art/GroundTile.png";
    const string TilePath = "Assets/Art/GroundTile.asset";
    const int   PPU        = 32;     // pixels per unit
    const int   Repeat     = 3;      // จำนวนฉากต่อกันแนวนอน (สลับกลับด้านให้ขอบต่อกัน)
    const float GroundTopY = -4.3f;  // ความสูงของพื้นทางเท้าในภาพ

    [MenuItem("Lost Parcel/Build Level 1 Scene")]
    static void Build()
    {
        Directory.CreateDirectory("Assets/Art");
        foreach (var t in new[] { "Ground", "Parcel", "Hazard", "Goal" }) EnsureTag(t);

        var bg = ImportSprite(BgPath);
        if (bg == null) { Debug.LogError("ไม่พบรูป " + BgPath); return; }

        float w = bg.bounds.size.x;
        float totalW = w * Repeat;

        // ---------- Background ----------
        var bgRoot = new GameObject("Background");
        for (int i = 0; i < Repeat; i++)
        {
            var go = new GameObject("BG_" + i);
            go.transform.SetParent(bgRoot.transform);
            go.transform.position = new Vector3((i - (Repeat - 1) / 2f) * w, 0, 0);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = bg;
            sr.sortingOrder = -10;
            sr.flipX = (i % 2 == 1);
        }

        // ---------- Ground Tilemap ----------
        var tile = MakeGroundTile();
        var gridGo = new GameObject("Grid");
        gridGo.AddComponent<Grid>();
        gridGo.transform.position = new Vector3(0, GroundTopY, 0);

        var groundGo = new GameObject("Ground");
        groundGo.transform.SetParent(gridGo.transform, false);
        groundGo.tag = "Ground";
        var tm = groundGo.AddComponent<Tilemap>();
        var tr = groundGo.AddComponent<TilemapRenderer>();
        tr.sortingOrder = 0;
        groundGo.AddComponent<TilemapCollider2D>();

        int half = Mathf.CeilToInt(totalW / 2f);
        for (int x = -half; x < half; x++)
        {
            tm.SetTile(new Vector3Int(x, -1, 0), tile);
            tm.SetTile(new Vector3Int(x, -2, 0), tile);
        }

        // ---------- Start / Goal ----------
        var start = new GameObject("StartPoint");
        start.transform.position = new Vector3(-totalW / 2f + 3f, GroundTopY + 1.5f, 0);

        var goal = new GameObject("Goal");
        goal.tag = "Goal";
        goal.transform.position = new Vector3(totalW / 2f - 4f, GroundTopY + 1f, 0);
        var gsr = goal.AddComponent<SpriteRenderer>();
        gsr.sprite = tile.sprite;
        gsr.color = new Color(1f, 0.85f, 0.1f, 0.6f);
        gsr.sortingOrder = 1;
        goal.transform.localScale = new Vector3(1.5f, 2f, 1);
        var col = goal.AddComponent<BoxCollider2D>();
        col.isTrigger = true;

        // ---------- Camera ----------
        var cam = Camera.main;
        if (cam == null) cam = new GameObject("Main Camera", typeof(Camera)).GetComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 6.5f;
        cam.transform.position = new Vector3(start.transform.position.x + 4f, GroundTopY + 3.9f, -10);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("สร้างด่าน 1 เสร็จแล้ว: ขยับ StartPoint / Goal ได้ตามต้องการ");
    }

    static Sprite ImportSprite(string path)
    {
        AssetDatabase.ImportAsset(path);
        var imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp == null) return null;
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        imp.spritePixelsPerUnit = PPU;
        imp.filterMode = FilterMode.Point;
        imp.mipmapEnabled = false;
        imp.textureCompression = TextureImporterCompression.Uncompressed;
        imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static Tile MakeGroundTile()
    {
        var tex = new Texture2D(PPU, PPU);
        var px = new Color[PPU * PPU];
        for (int i = 0; i < px.Length; i++) px[i] = Color.white;
        tex.SetPixels(px);
        File.WriteAllBytes(TexPath, tex.EncodeToPNG());
        var sprite = ImportSprite(TexPath);

        var tile = AssetDatabase.LoadAssetAtPath<Tile>(TilePath);
        if (tile == null)
        {
            tile = ScriptableObject.CreateInstance<Tile>();
            AssetDatabase.CreateAsset(tile, TilePath);
        }
        tile.sprite = sprite;
        tile.color = new Color(0.2f, 0.8f, 0.3f, 0.35f); // โปร่งใสไว้ดูแนวพื้นตอนออกแบบ
        EditorUtility.SetDirty(tile);
        AssetDatabase.SaveAssets();
        return tile;
    }

    static void EnsureTag(string tag)
    {
        var tm = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var tags = tm.FindProperty("tags");
        for (int i = 0; i < tags.arraySize; i++)
            if (tags.GetArrayElementAtIndex(i).stringValue == tag) return;
        tags.InsertArrayElementAtIndex(tags.arraySize);
        tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
        tm.ApplyModifiedProperties();
    }
}
