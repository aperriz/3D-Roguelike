using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR
[CustomEditor(typeof(PlayerController))]
public class PlayerControllerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        PlayerController playerController = (PlayerController)target;

        GUILayout.Space(10);
        GUILayout.Label("Debug Functions", EditorStyles.boldLabel);

        if (GUILayout.Button("Play Attack"))
        {
            playerController.PrimaryAttack();
        }

        if (GUILayout.Button("Play Ability 1"))
        {
            playerController.UseAbillity1();
        }

        if (GUILayout.Button("Play Ability 2"))
        {
            playerController.UseAbillity2();
        }

        if (GUILayout.Button("Play Ability 3"))
        {
            playerController.UseAbillity3();
        }

        if (GUILayout.Button("Enable Components"))
        {
            playerController.EnableComponentsFromButton();
        }
    }
}
#endif