using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class RoomDebugger : MonoBehaviour
{
    public DungeonGenerator dungeonGenerator;

    [Header("Settings")]
    public Color roomColor = Color.green;
    public Color connectionColor = Color.cyan;
    public Vector3 labelOffset = Vector3.up * 2f;
    public bool showConnections = true;
    public bool showLabels = true;

    private void OnDrawGizmos()
    {
        if (!Application.isPlaying)
            return;

        if (dungeonGenerator == null)
            dungeonGenerator = FindFirstObjectByType<DungeonGenerator>();

        if (dungeonGenerator == null || dungeonGenerator.placedRooms == null)
            return;

        Gizmos.color = roomColor;

        foreach (var kvp in dungeonGenerator.placedRooms)
        {
            Vector2Int pos = kvp.Key;
            GameObject roomObj = kvp.Value;

            if (roomObj == null)
                continue;

            Vector3 worldPos = roomObj.transform.position;

            // Draw a small cube to represent the room
            Gizmos.DrawCube(worldPos, Vector3.one * 2f);

            if (showLabels)
            {
#if UNITY_EDITOR
                UnityEditor.Handles.Label(worldPos + labelOffset, $"({pos.x},{pos.y})");
#endif
            }

            if (showConnections)
            {
                // Draw lines to adjacent rooms
                Vector2Int[] directions = {
                    Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right
                };

                foreach (var dir in directions)
                {
                    Vector2Int neighborPos = pos + dir;
                    if (dungeonGenerator.placedRooms.ContainsKey(neighborPos))
                    {
                        Vector3 neighborWorldPos = dungeonGenerator.placedRooms[neighborPos].transform.position;
                        Gizmos.color = connectionColor;
                        Gizmos.DrawLine(worldPos, neighborWorldPos);
                    }
                }
            }
        }
    }
}