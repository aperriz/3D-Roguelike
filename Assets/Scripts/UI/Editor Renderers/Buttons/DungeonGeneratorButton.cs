//using UnityEditor;
//using UnityEngine;

//#if UNITY_EDITOR
//[CustomEditor(typeof(DungeonGeneratorRevamp))]
//public class DungeonGeneratorButton : Editor
//{

//    override public void OnInspectorGUI()
//    {
//        DrawDefaultInspector();

//        DungeonGeneratorRevamp myScript = (DungeonGeneratorRevamp)target;

//        if (GUILayout.Button("Generate Dungeon"))
//        {
//            myScript.GenerateDungeon();
//        }

//        if (GUILayout.Button("Generate Room"))
//            myScript.GenerateRoom();

//        if (GUILayout.Button("Generate Grid"))
//            myScript.GenerateGrid();

//        if (GUILayout.Button("Select Off Limits"))
//            myScript.SelectOffLimits();

//        if (GUILayout.Button("Print Cell Map"))
//            myScript.PrintCellMap();

//        if (GUILayout.Button("Destroy Dungeon"))
//        {
//            myScript.Clear();
//        }
//    }

//}
//#endif