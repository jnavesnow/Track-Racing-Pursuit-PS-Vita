using UnityEditor;
using UnityEngine;

public static class PrepareNewAssets
{
    public static void Run()
    {
        AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
        AssetDatabase.ForceReserializeAssets();
        AssetDatabase.SaveAssets();
        Debug.Log("[PrepareNewAssets] reserialized all assets for Unity 2017");
    }
}
