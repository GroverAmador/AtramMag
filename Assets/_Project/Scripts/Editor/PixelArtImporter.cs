using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

namespace AtramMag.EditorTools
{
    /// <summary>
    /// Ajustes de importación pixel art para Assets/_Project/Art/Sprites:
    /// filtro Point, sin compresión, sin mipmaps. PPU por escala para que el cuadro mida siempre 2 unidades:
    ///   Exploration (cuadro 24 px) -> PPU 12 · Combat (cuadro 64 px) -> PPU 32 · NPC/Enemies placeholder -> PPU 32.
    /// Todo el arte vive bajo una carpeta Resources para cargarse por nombre (ArtLibrary). Para sustituir un
    /// placeholder, sobrescribe el PNG con el mismo nombre.
    /// </summary>
    public class PixelArtImporter : AssetPostprocessor
    {
        public const string Root = "Assets/_Project/Art/Resources/Sprites/";

        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(Root)) return;
            var ti = (TextureImporter)assetImporter;
            ti.textureType = TextureImporterType.Sprite;
            ti.filterMode = FilterMode.Point;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = true;
            ti.spritePixelsPerUnit = assetPath.Contains("/Exploration/") ? 12f : assetPath.Contains("/Combat/") ? 32f
                : (assetPath.Contains("/NPC/") || assetPath.Contains("/Enemies/")) ? 32f : 16f;
            // Hojas animadas: Multiple (cortadas por manifest). Placeholders y retratos: Single con pivote en los pies.
            bool sheet = assetPath.Contains("/Exploration/") || assetPath.Contains("/Combat/");
            ti.spriteImportMode = sheet ? SpriteImportMode.Multiple : SpriteImportMode.Single;
            if (!sheet) { var s = new TextureImporterSettings(); ti.ReadTextureSettings(s); s.spriteAlignment = (int)SpriteAlignment.BottomCenter; ti.SetTextureSettings(s); }
        }

        [Serializable] class SpriteEntry { public string name; public int x, y, w, h; }
        [Serializable] class SheetEntry { public string file; public List<SpriteEntry> sprites; }
        [Serializable] class Manifest { public List<SheetEntry> sheets; }

        /// <summary>Corta las hojas de personajes según characters_manifest.json (pivote en los pies).</summary>
        [MenuItem("AtramMag/Arte/Cortar hojas de personajes (manifest)")]
        public static void SliceCharacterSheets()
        {
            string dir = Root + "Characters/";
            string manifestPath = dir + "characters_manifest.json";
            if (!File.Exists(manifestPath)) { Debug.LogWarning($"[PixelArt] No existe {manifestPath}"); return; }
            var manifest = JsonUtility.FromJson<Manifest>(File.ReadAllText(manifestPath));
            var factory = new SpriteDataProviderFactories();
            factory.Init();
            int done = 0;
            foreach (var sheet in manifest.sheets)
            {
                string path = dir + sheet.file;
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) { Debug.LogWarning($"[PixelArt] No se encontró {path}"); continue; }
                var dp = factory.GetSpriteEditorDataProviderFromObject(importer);
                dp.InitSpriteEditorDataProvider();

                // Conservar los IDs existentes por nombre para no romper referencias.
                var existing = new Dictionary<string, GUID>();
                foreach (var r in dp.GetSpriteRects()) existing[r.name] = r.spriteID;

                var rects = new List<SpriteRect>();
                var pairs = new List<SpriteNameFileIdPair>();
                foreach (var s in sheet.sprites)
                {
                    var id = existing.TryGetValue(s.name, out var g) ? g : GUID.Generate();
                    rects.Add(new SpriteRect
                    {
                        name = s.name, spriteID = id, rect = new Rect(s.x, s.y, s.w, s.h),
                        alignment = SpriteAlignment.BottomCenter, pivot = new Vector2(0.5f, 0f)
                    });
                    pairs.Add(new SpriteNameFileIdPair(s.name, id));
                }
                dp.SetSpriteRects(rects.ToArray());
                dp.GetDataProvider<ISpriteNameFileIdDataProvider>()?.SetNameFileIdPairs(pairs);
                dp.Apply();
                importer.SaveAndReimport();
                done++;
            }
            Debug.Log($"[PixelArt] {done} hojas cortadas.");
        }
    }
}
