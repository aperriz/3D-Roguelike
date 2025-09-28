#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEditor.AddressableAssets;
using System.Linq;
using System.IO;

public class AddressableAssigner : EditorWindow
{
    public string classType;
    public string addressableTag;
    public string searchPath;
    public string searchTag;
    private bool useSearchTag = false;

    [UnityEditor.MenuItem("Tools/Assign Addressables")]
    public static void ShowWindow()
    {
        GetWindow<AddressableAssigner>("Addressable Tagger").Show();
    }

    private void OnGUI()
    {
        GUILayout.Label("Assign Addressables", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        classType = EditorGUILayout.TextField(new GUIContent("Object Class To Tag", 
            "The type of object to tag. For example: 'GameObject', 'Material', 'Texture2D', etc."), classType);

        addressableTag = EditorGUILayout.TextField(new GUIContent("Tag To Assign", "The addressable tag to assign to the object."), addressableTag);

        searchPath = EditorGUILayout.TextField(new GUIContent("Search Path", "The path to search for the object. For example: 'Assets/Resources/Materials'."), searchPath);

        searchTag = useSearchTag ? EditorGUILayout.TextField(new GUIContent("Search Tag", "The tag to search for. For example: 'Player'."), searchTag) : "";

        EditorGUILayout.Space();
        useSearchTag = EditorGUILayout.Toggle(new GUIContent("Use Search Tag", "Whether to use the search tag or not."), useSearchTag);

        EditorGUILayout.Space();

        if (GUILayout.Button("Assign Addressables"))
        {
            AssignAddressables();
        }
    }

    public void AssignAddressables()
    {
        bool cont = EditorUtility.DisplayDialog("Confirm", $"Tag all '{classType}' assets in: \n\n'{searchPath}'\n\n With label:\n'{addressableTag}'?", "Yes", "No");

        if (!cont)
            return;

        var settings = AddressableAssetSettingsDefaultObject.GetSettings(true);

        if (addressableTag == null || addressableTag == "")
        {
            Debug.LogError("Addressable Tag is empty.");
            return;
        }
        if (searchPath == null || searchPath == "")
        {
            Debug.LogError("Search Path is empty.");
            return;
        }
        if (classType == null || classType == "")
        {
            Debug.LogError("Class Type is empty.");
            return;
        }

        if (useSearchTag && (searchTag == null || searchTag == ""))
        {
            Debug.LogError("Search Tag is empty.");
            return;
        }


        if (!settings.GetLabels().Contains(addressableTag))
        {
            Debug.LogError($"Addressable Tag {addressableTag} doesn't exist!");

            bool confirm = EditorUtility.DisplayDialog("Addressable Tag doesn't exist", $"The addressable tag {addressableTag} doesn't exist. Do you want to create it?", "Yes", "No");
            if (confirm)
            {
                settings.AddLabel(addressableTag);
                Debug.Log($"Addressable Tag {addressableTag} created.");
            }
            else
            {
                return;
            }
        }

        string[] guids = AssetDatabase.FindAssets($"t:{classType}", new[] { searchPath });
        foreach (string guid in guids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            
            if(useSearchTag)
            {
                var labels = AssetDatabase.GetLabels(AssetDatabase.LoadAssetAtPath<Object>(assetPath));
                if (!labels.Contains(searchTag))
                {
                    Debug.Log($"Skipping {assetPath} because it doesn't have the tag {searchTag}");
                    continue;
                }
            }

            var entry = settings.CreateOrMoveEntry(AssetDatabase.AssetPathToGUID(assetPath), settings.DefaultGroup);
        
            if(entry == null)
            {
                Debug.LogError($"Failed to create entry for {assetPath}");
                continue;
            }

            if (entry.labels.Contains(addressableTag))
            {
                Debug.Log($"Skipping {assetPath} because it already has the tag {addressableTag}");
                continue;
            }
            
            entry.SetLabel(addressableTag, true);
            entry.address = Path.GetFileNameWithoutExtension(assetPath);
            Debug.Log($"Assigned {addressableTag} to {assetPath}");
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Addressables assigned.");
    }
}

#endif