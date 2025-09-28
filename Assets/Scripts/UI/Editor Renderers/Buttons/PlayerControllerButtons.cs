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

        if (GUILayout.Button("Play Weapon Ability"))
        {
            playerController.UseWeaponAbility();
        }

        if (GUILayout.Button("Play Class Ability"))
        {
            playerController.UseClassAbility();
        }

        if (GUILayout.Button("Enable Components"))
        {
            playerController.EnableComponentsFromButton();
        }
    }
}

[CustomEditor(typeof(PlayerInventory))]
public class PlayerInventoryEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        PlayerInventory playerInventory = (PlayerInventory)target;

        GUILayout.Space(10);
        GUILayout.Label("Debug Functions", EditorStyles.boldLabel);

        if (GUILayout.Button("Swap Weapon"))
        {
            playerInventory.DebugSetWeapon();
        }

        if (GUILayout.Button("Swap Potion"))
        {
            playerInventory.DebugSetPotion();
        }
    }
}
#endif