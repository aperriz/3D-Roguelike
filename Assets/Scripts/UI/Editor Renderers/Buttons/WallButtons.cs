using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR
[CustomEditor(typeof(WallGenerator))]
public class WallGeneratorButton : Editor
{
    //SerializedProperty curvedSegments, curvedAngle, curved, curveType;

    //private void OnEnable()
    //{
    //    curved = serializedObject.FindProperty("curved");
    //    curvedSegments = serializedObject.FindProperty("wallSegments");
    //    curvedAngle = serializedObject.FindProperty("wallAngle");
    //    curveType = serializedObject.FindProperty("curvedWallType");
    //}

    override public void OnInspectorGUI()
    {
        serializedObject.Update();

        DrawDefaultInspector();

        WallGenerator myScript = (WallGenerator)target;

        EditorGUILayout.Space();

        if (GUILayout.Button("Generate Wall"))
        {
            myScript.GenerateWall();
        }

        if (GUILayout.Button("Destroy Wall"))
        {
            myScript.DestroyAllWalls();
        }


    }

}
#endif