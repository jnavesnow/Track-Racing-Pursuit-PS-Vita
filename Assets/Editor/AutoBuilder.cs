using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class AutoBuilder
{
    private const string RawBuildPath = @"C:\Projects\TRP_New\Builds\PSP2_Raw";

    // Game icon + LiveArea images (made by Tools/VitaLiveArea/make_livearea.py)
    // replace Unity's placeholder sce_sys images in every build.
    private static void CopyLiveArea()
    {
        string src = @"C:\Projects\TRP_New\Tools\VitaLiveArea\sce_sys";
        string dst = Path.Combine(RawBuildPath, "sce_sys");
        if (!Directory.Exists(src))
        {
            Debug.LogWarning("[AutoBuilder] No LiveArea images at " + src);
            return;
        }
        foreach (string f in Directory.GetFiles(src, "*.png", SearchOption.AllDirectories))
        {
            string target = Path.Combine(dst, f.Substring(src.Length + 1));
            Directory.CreateDirectory(Path.GetDirectoryName(target));
            File.Copy(f, target, true);
            Debug.Log("[AutoBuilder] LiveArea: " + target);
        }
    }

    public static void BuildVita()
    {
        AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
        OptimizeNewTextures.Run();
        AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
        PlayerSettings.strippingLevel = StrippingLevel.Disabled;
        PlayerSettings.scriptingRuntimeVersion = ScriptingRuntimeVersion.Latest;
        PlayerSettings.SetApiCompatibilityLevel(BuildTargetGroup.Standalone, ApiCompatibilityLevel.NET_4_6);
        PlayerSettings.SetApiCompatibilityLevel(BuildTargetGroup.PSP2, ApiCompatibilityLevel.NET_4_6);

        // Vita home screen name (param.sfo TITLE / STITLE).
        PlayerSettings.productName = "Track Racing";
        PlayerSettings.PSVita.shortTitle = "Track Racing";

        string[] scenes = GetScenes();
        if (scenes.Length == 0)
        {
            Debug.LogError("[AutoBuilder] No scenes found to build for PSP2.");
            return;
        }

        Debug.Log("[AutoBuilder] Building " + scenes.Length + " scene(s) for PSP2 into " + RawBuildPath);
        for (int i = 0; i < scenes.Length; i++)
        {
            Debug.Log("[AutoBuilder]   scene: " + scenes[i]);
        }

        if (Directory.Exists(RawBuildPath))
        {
            Directory.Delete(RawBuildPath, true);
        }
        Directory.CreateDirectory(RawBuildPath);

        string result = BuildPipeline.BuildPlayer(
            scenes,
            RawBuildPath,
            BuildTarget.PSP2,
            BuildOptions.None);

        // Unity 2017 returns an "N errors" summary string even when the player
        // was produced successfully (asset import warnings are counted). Use
        // the actual player artifact as the success signal.
        string[] players = Directory.GetFiles(RawBuildPath, "*.self", SearchOption.TopDirectoryOnly);
        if (players.Length > 0 && new FileInfo(players[0]).Length > 0)
        {
            if (!string.IsNullOrEmpty(result))
            {
                Debug.LogWarning("[AutoBuilder] BuildPlayer reported: " + result);
            }
            CopyLiveArea();
            Debug.Log("[AutoBuilder] PSP2 build succeeded.");
        }
        else
        {
            Debug.LogError("[AutoBuilder] PSP2 build failed: " + result);
        }
    }

    public static void FixMeshBounds()
    {
        AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
        string[] meshGuids = AssetDatabase.FindAssets("t:Mesh", new[] { "Assets/Mesh" });
        int changed = 0;
        int checkedCount = 0;
        for (int i = 0; i < meshGuids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(meshGuids[i]);
            Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh == null || mesh.vertexCount <= 0)
            {
                continue;
            }
            checkedCount++;
            Bounds before = mesh.bounds;
            mesh.RecalculateBounds();
            if (before.center != mesh.bounds.center || before.extents != mesh.bounds.extents)
            {
                EditorUtility.SetDirty(mesh);
                changed++;
            }
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
        Debug.Log("[AutoBuilder] Mesh bounds fix complete: checked=" + checkedCount + " changed=" + changed);
    }

    public static void FixCityColliderMeshes()
    {
        AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
        string scenePath = "Assets/City.unity";
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

        var allMeshes = new List<Mesh>();
        string[] meshGuids = AssetDatabase.FindAssets("t:Mesh");
        for (int i = 0; i < meshGuids.Length; i++)
        {
            Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(AssetDatabase.GUIDToAssetPath(meshGuids[i]));
            if (mesh != null)
            {
                allMeshes.Add(mesh);
            }
        }

        MeshCollider[] colliders = UnityEngine.Object.FindObjectsOfType<MeshCollider>();
        int changed = 0;
        int unresolved = 0;
        for (int i = 0; i < colliders.Length; i++)
        {
            MeshCollider collider = colliders[i];
            Mesh current = collider.sharedMesh;
            if (current != null && current.vertexCount > 0)
            {
                continue;
            }

            string stubPath = (current != null) ? AssetDatabase.GetAssetPath(current) : string.Empty;
            string stubName = !string.IsNullOrEmpty(stubPath)
                ? Path.GetFileNameWithoutExtension(stubPath)
                : ((current != null) ? current.name : "null");
            string baseName = Regex.Replace(stubName, @"_\d+$", string.Empty);
            var candidatePattern = new Regex(@"^" + Regex.Escape(baseName) + @"(_\d+)+$", RegexOptions.IgnoreCase);

            Mesh best = null;
            int bestVertices = 0;
            string bestPath = string.Empty;
            for (int j = 0; j < allMeshes.Count; j++)
            {
                Mesh candidate = allMeshes[j];
                if (candidate == null || candidate.vertexCount <= bestVertices)
                {
                    continue;
                }
                string candidatePath = AssetDatabase.GetAssetPath(candidate);
                string candidateName = Path.GetFileNameWithoutExtension(candidatePath);
                if (candidateName.Equals(baseName, StringComparison.OrdinalIgnoreCase) ||
                    candidatePattern.IsMatch(candidateName))
                {
                    best = candidate;
                    bestVertices = candidate.vertexCount;
                    bestPath = candidatePath;
                }
            }

            if (best == null)
            {
                unresolved++;
                Debug.LogWarning("[AutoBuilder] Empty MeshCollider unresolved: " + collider.gameObject.name + " stub=" + stubName);
                continue;
            }

            collider.sharedMesh = best;
            changed++;
            Debug.Log("[AutoBuilder] Fixed MeshCollider " + collider.gameObject.name + ": " + stubPath + " -> " + bestPath + " (" + bestVertices + " verts)");
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[AutoBuilder] City collider fix complete: changed=" + changed + " unresolved=" + unresolved);
    }

    private static string[] GetScenes()
    {
        List<string> scenes = new List<string>();

        EditorBuildSettingsScene[] enabled = EditorBuildSettings.scenes;
        if (enabled != null)
        {
            for (int i = 0; i < enabled.Length; i++)
            {
                if (enabled[i].enabled && !string.IsNullOrEmpty(enabled[i].path))
                {
                    scenes.Add(enabled[i].path);
                }
            }
        }

        if (scenes.Count > 0)
        {
            return scenes.ToArray();
        }

        string projectRoot = Path.GetDirectoryName(Application.dataPath);
        string sceneFolder = Path.Combine(Application.dataPath, "Scenes");
        string[] files = Directory.Exists(sceneFolder)
            ? Directory.GetFiles(sceneFolder, "*.unity", SearchOption.AllDirectories)
            : new string[0];

        // This project currently keeps its scenes in Assets/, so fall back to a
        // recursive search there when Assets/Scenes does not contain any scenes.
        if (files.Length == 0)
        {
            files = Directory.GetFiles(Application.dataPath, "*.unity", SearchOption.AllDirectories);
        }

        Array.Sort(files, StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < files.Length; i++)
        {
            string relative = files[i].Substring(projectRoot.Length).Replace('\\', '/');
            relative = relative.TrimStart('/');
            if (relative.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase))
            {
                scenes.Add(relative);
            }
        }

        return scenes.ToArray();
    }
}
