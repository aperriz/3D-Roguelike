using UnityEngine;
using UnityEditor;
using System.IO;

public class EnableReadWriteOnMeshes
{
    [MenuItem("Tools/Enable Read/Write on All Meshes in Folder")]
    static void EnableReadWrite()
    {
        string targetFolder = "Assets/PolygonDungeon/Models"; // Change this to your folder
        string[] assetPaths = Directory.GetFiles(targetFolder, "*.fbx", SearchOption.AllDirectories);

        int modifiedCount = 0;

        foreach (string path in assetPaths)
        {
            if (path.EndsWith(".fbx") || path.EndsWith(".obj") || path.EndsWith(".asset"))
            {
                string assetPath = path.Replace("\\", "/");

                ModelImporter importer = AssetImporter.GetAtPath(assetPath) as ModelImporter;
                if (importer != null)
                {
                    if (!importer.isReadable)
                    {
                        importer.isReadable = true;
                        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
                        Debug.Log($"Enabled Read/Write on: {assetPath}");
                        modifiedCount++;
                    }
                }
            }
        }

        Debug.Log($"Finished. Modified {modifiedCount} mesh(es).");
    }
}
