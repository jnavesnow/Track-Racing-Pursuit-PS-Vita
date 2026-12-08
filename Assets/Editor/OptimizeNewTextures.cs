using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class OptimizeNewTextures
{
    private const string Psp2Platform = "PSP2";

    public static void Run()
    {
        HashSet<string> opaque = ReadSet("opaque_textures.txt");
        HashSet<string> alpha = ReadSet("alpha_textures.txt");
        int compressed = 0;
        int rgba = 0;

        foreach (string assetPath in AssetDatabase.GetAllAssetPaths())
        {
            if (!assetPath.StartsWith("Assets/", System.StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }
            if (!opaque.Contains(assetPath) && !alpha.Contains(assetPath))
            {
                continue;
            }

            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
            {
                continue;
            }

            bool isOpaque = opaque.Contains(assetPath);
            importer.mipmapEnabled = false;
            importer.anisoLevel = 0;
            importer.maxTextureSize = 512;

            TextureImporterPlatformSettings settings = importer.GetPlatformTextureSettings(Psp2Platform);
            settings.name = Psp2Platform;
            settings.overridden = true;
            settings.maxTextureSize = 512;
            settings.crunchedCompression = false;
            settings.allowsAlphaSplitting = false;
            if (isOpaque)
            {
                settings.format = TextureImporterFormat.ETC_RGB4;
                settings.textureCompression = TextureImporterCompression.Compressed;
                settings.compressionQuality = 50;
                compressed++;
            }
            else
            {
                settings.format = TextureImporterFormat.PVRTC_RGBA4;
                settings.textureCompression = TextureImporterCompression.Compressed;
                settings.compressionQuality = 50;
                rgba++;
            }
            importer.SetPlatformTextureSettings(settings);
            importer.SaveAndReimport();
        }
        Debug.Log("[OptimizeNewTextures] compressed=" + compressed + " rgba=" + rgba);
    }

    private static HashSet<string> ReadSet(string fileName)
    {
        HashSet<string> result = new HashSet<string>();
        string path = Path.Combine(Application.dataPath, "Editor", fileName);
        if (!File.Exists(path)) { return result; }
        foreach (string line in File.ReadAllLines(path))
        {
            string trimmed = line.Trim();
            if (trimmed.Length == 0) { continue; }
            if (!trimmed.StartsWith("Assets/", System.StringComparison.OrdinalIgnoreCase)) { trimmed = "Assets/" + trimmed; }
            result.Add(trimmed);
        }
        return result;
    }
}
