using UnityEngine;
using UnityEditor;
using Mirror;
using System.Collections.Generic;

public class PrefabConsistencyChecker : EditorWindow
{
    [MenuItem("Tools/Prefab Consistency Checker")]
    public static void ShowWindow()
    {
        GetWindow<PrefabConsistencyChecker>("Prefab Consistency Checker");
    }

    private Vector2 scrollPos;
    private List<string> mismatches = new();

    private void OnGUI()
    {
        if (GUILayout.Button("Check All Networked Prefabs"))
        {
            mismatches.Clear();
            CheckPrefabs();
        }

        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);
        foreach (var mismatch in mismatches)
        {
            EditorGUILayout.HelpBox(mismatch, MessageType.Error);
        }
        EditorGUILayout.EndScrollView();
    }

    private void CheckPrefabs()
    {
        string[] prefabGUIDs = AssetDatabase.FindAssets("t:Prefab");

        foreach (string guid in prefabGUIDs)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);

            if (prefab == null)
                continue;

            var netIdentity = prefab.GetComponent<NetworkIdentity>();
            if (netIdentity == null)
                continue; // Not a networked prefab

            var netBehaviours = prefab.GetComponents<NetworkBehaviour>();

            for (int i = 0; i < netBehaviours.Length; i++)
            {
                if (netBehaviours[i] == null)
                {
                    mismatches.Add($"Missing NetworkBehaviour on prefab '{prefab.name}' at index {i}. (Broken script?)");
                }
            }

            if (netBehaviours.Length == 0)
            {
                mismatches.Add($"Prefab '{prefab.name}' has NetworkIdentity but no NetworkBehaviours.");
            }
        }

        if (mismatches.Count == 0)
        {
            mismatches.Add("All networked prefabs are consistent!");
        }
    }
}
