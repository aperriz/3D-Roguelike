using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR
[CustomEditor(typeof(FloorGenerator))]
public class FloorGeneratorButton : Editor
{

    override public void OnInspectorGUI()
    {
        DrawDefaultInspector();

        FloorGenerator myScript = (FloorGenerator)target;

        if (GUILayout.Button("Generate Floor"))
        {
            myScript.GenerateFloor();
        }

        if (GUILayout.Button("Destroy Floor"))
        {
            myScript.DestroyAllFloors();
        }
    }

}
#endif