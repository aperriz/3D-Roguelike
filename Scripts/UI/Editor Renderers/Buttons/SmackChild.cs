using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR
[CustomEditor(typeof(SmackSenseIntoChildren))]
public class SmackChild : Editor
{

    override public void OnInspectorGUI()
    {
        DrawDefaultInspector();

        SmackSenseIntoChildren myScript = (SmackSenseIntoChildren)target;

        if (GUILayout.Button("Get your ass to your room"))
        {
            myScript.SmackSenseIntoChildrenFunc();
        }
    }

}
#endif