using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR

[CustomEditor(typeof(EnemyVision))]
public class FOVDraw : Editor
{
    private void OnSceneGUI()
    {
        EnemyVision fov = (EnemyVision)target;

        if (fov.showSight)
        {
            Handles.color = Color.white;
            Handles.DrawWireArc(fov.transform.position, Vector3.up, Vector3.forward, 360, fov.enemyAIController.enemy.aggroRange);

            Vector3 angleA = fov.DirFromAngle(-fov.viewAngle / 2, false);
            Vector3 angleB = fov.DirFromAngle(fov.viewAngle / 2, false);

            Handles.color = Color.blue;

            Handles.DrawLine(fov.transform.position, fov.transform.position + angleA * fov.enemyAIController.enemy.aggroRange);
            Handles.DrawLine(fov.transform.position, fov.transform.position + angleB * fov.enemyAIController.enemy.aggroRange);

            if(fov.hasTarget)
            {
                Handles.color = Color.red;
                Handles.DrawLine(fov.transform.position, fov.GetCurrentTarget().transform.position);
            }
        }
    }
}

[CustomEditor(typeof(EnemyAIController))]
public class RoamDraw : Editor
{
    private void OnSceneGUI()
    {
        EnemyAIController eaic = (EnemyAIController)target;

        if (eaic.showRoam)
        {
            Handles.color = Color.white;

            // Mark corner points
            Handles.DrawSolidDisc(eaic.maxRoamPointA + eaic.spawnpoint, Vector3.up, 0.1f);
            Handles.DrawSolidDisc(eaic.maxRoamPointB + eaic.spawnpoint, Vector3.up, 0.1f);

            // Draw dotted rectangle
            Handles.color = Color.green;
            Handles.DrawDottedLine(eaic.maxRoamPointA + eaic.transform.position, new Vector3(eaic.maxRoamPointA.x, eaic.maxRoamPointB.y, eaic.maxRoamPointB.z) + eaic.transform.position, 2f);
            Handles.DrawDottedLine(eaic.maxRoamPointB + eaic.transform.position, new Vector3(eaic.maxRoamPointB.x, eaic.maxRoamPointA.y, eaic.maxRoamPointA.z) + eaic.transform.position, 2f);
            Handles.DrawDottedLine(eaic.maxRoamPointA + eaic.transform.position, new Vector3(eaic.maxRoamPointB.x, eaic.maxRoamPointA.y, eaic.maxRoamPointA.z) + eaic.transform.position, 2f);
            Handles.DrawDottedLine(eaic.maxRoamPointB + eaic.transform.position, new Vector3(eaic.maxRoamPointA.x, eaic.maxRoamPointB.y, eaic.maxRoamPointB.z) + eaic.transform.position, 2f);
        }

        if (eaic.showAttackRange)
        {
            Handles.color = Color.red;
            Handles.DrawWireArc(eaic.transform.position, Vector3.up, Vector3.forward, 360, eaic.enemy.attackRange);
        }
    }
}
#endif