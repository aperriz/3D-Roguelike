using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR
[CustomEditor(typeof(Attack))]
public class AttackModifier : Editor
{
    override public void OnInspectorGUI()
    {
        Attack myScript = (Attack)target;

        // Draw the default inspector for the common fields
        myScript.attackName = EditorGUILayout.TextField("Attack Name", myScript.attackName);
        myScript.description = EditorGUILayout.TextField("Attack Description", myScript.description);
        myScript.attackCooldown = EditorGUILayout.FloatField("Attack Cooldown", myScript.attackCooldown);
        myScript.damage = EditorGUILayout.IntField("Damage", myScript.damage);
        myScript.damageType = (Weapons.DamageType)EditorGUILayout.EnumPopup("Damage Type", myScript.damageType);
        myScript.attackType = (Weapons.AttackType)EditorGUILayout.EnumPopup("Attack Type", myScript.attackType);
        myScript.elementalType = (Weapons.ElementalType)EditorGUILayout.EnumPopup("Elemental Type", myScript.elementalType);
        myScript.onHit = (PassiveAbility)EditorGUILayout.ObjectField("On Hit Ability", myScript.onHit, typeof(PassiveAbility), false);

        // Conditionally display fields based on the selected attack type
        if (myScript.attackType == Weapons.AttackType.Melee)
        {
            EditorGUILayout.LabelField("Melee Settings", EditorStyles.boldLabel);
            myScript.meleeRange = EditorGUILayout.FloatField("Melee Range", myScript.meleeRange);
            myScript.meleeKnockback = EditorGUILayout.FloatField("Melee Knockback", myScript.meleeKnockback);
        }
        else if (myScript.attackType == Weapons.AttackType.Ranged)
        {
            EditorGUILayout.LabelField("Ranged Settings", EditorStyles.boldLabel);
            myScript.projectileSpeed = EditorGUILayout.FloatField("Projectile Speed", myScript.projectileSpeed);
            //myScript.homingProjectile = EditorGUILayout.Toggle("Homing Projectile", myScript.homingProjectile);
            myScript.projectileLifetime = EditorGUILayout.FloatField("Projectile Lifetime", myScript.projectileLifetime);
            myScript.projectilePrefab = (GameObject)EditorGUILayout.ObjectField("Projectile Prefab", myScript.projectilePrefab, typeof(GameObject), false);
            myScript.projectileSpawnPoint = EditorGUILayout.Vector3Field("Projectile Spawn Point", myScript.projectileSpawnPoint);
        }

        // Apply changes to the serialized object
        if (GUI.changed)
        {
            EditorUtility.SetDirty(myScript);
        }
    }
}
#endif
