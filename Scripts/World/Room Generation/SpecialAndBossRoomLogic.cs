using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static DungeonGenerator;

public class SpecialAndBossRoomLogic
{
    private Cell[,] board;
    private Dictionary<Vector2Int, GameObject> placedRooms;
    private Rule[] rooms;
    private Transform parentTransform;
    private Vector2 offset;
    private Vector2Int startingRoomPosition;
    public DungeonGenerator dungeonGenerator;

    public SpecialAndBossRoomLogic(Cell[,] board, Dictionary<Vector2Int, GameObject> placedRooms, Rule[] rooms, Transform parentTransform, Vector2 offset, Vector2Int startingRoomPosition)
    {
        this.board = board;
        this.placedRooms = placedRooms;
        this.rooms = rooms;
        this.parentTransform = parentTransform;
        this.offset = offset;
        this.startingRoomPosition = startingRoomPosition;
    }

    public void BacktrackForSpecialAndBossRooms(Vector2Int size)
    {
        bool bossRoomPlaced = false; // Ensure only one boss room is placed

        for (int i = 0; i < size.x; i++)
        {
            for (int j = 0; j < size.y; j++)
            {
                Vector2Int position = new Vector2Int(i, j);
                Cell currentCell = board[i, j];

                // Skip starting room position explicitly
                if (position == startingRoomPosition) continue;

                if (IsDeadEnd(i, j))
                {
                    if (!bossRoomPlaced && !IsObligatoryRoom(position))
                    {
                        PlaceBossRoom(position, currentCell.status);
                        bossRoomPlaced = true;
                    }
                    else if (Random.value <= 0.5f && currentCell.visited) // 50% chance for special room at dead-end
                    {
                        PlaceSpecialRoom(position, currentCell.status);
                    }
                }
                else if (Random.value <= 0.05f && currentCell.visited) // 5% chance for special room elsewhere
                {
                    if (!IsObligatoryRoom(position))
                    {
                        PlaceSpecialRoom(position, currentCell.status);
                    }
                }
            }
        }
    }

    private bool IsDeadEnd(int x, int y)
    {
        int openCount = 0;
        Cell currentCell = board[x, y];

        foreach (bool status in currentCell.status)
        {
            if (status) openCount++;
        }

        return openCount == 1; // A dead end has only one open direction
    }

    private bool IsObligatoryRoom(Vector2Int position)
    {
        if (placedRooms.ContainsKey(position))
        {
            GameObject room = placedRooms[position];
            RoomBehaviour roomBehaviour = room.GetComponent<RoomBehaviour>();

            if (roomBehaviour != null)
            {
                foreach (var rule in rooms)
                {
                    GameObject[] loadedRooms = rule.LoadRooms();
                    if (loadedRooms != null && System.Array.Exists(loadedRooms, r => r == room))
                    {
                        // Exclude obligatory rooms
                        if (rule.obligatory)
                        {
                            return true;
                        }
                    }
                }
            }
        }

        return false; // Not an obligatory room
    }

    private void PlaceBossRoom(Vector2Int position, bool[] doorStatuses)
    {
        GameObject bossRoomPrefab = GetRoomPrefab("Boss_Rooms");
        if (bossRoomPrefab == null) return;

        Vector3 existingPosition = GetExistingRoomPosition(position); // Get position of the room being replaced
        RemoveExistingRoom(position); // Remove the existing room

        GameObject bossRoom = dungeonGenerator.PlaceRoom(bossRoomPrefab, existingPosition, Quaternion.identity, parentTransform);



        if (bossRoom != null)
        {
            placedRooms[position] = bossRoom;

            var newRoom = bossRoom.GetComponent<RoomBehaviour>();
            if (newRoom != null)
            {
                dungeonGenerator.UpdateRoom(bossRoom, doorStatuses);
                bossRoom.name = $"Boss Room {position.x}-{position.y}";
            }
        }
    }

    private void PlaceSpecialRoom(Vector2Int position, bool[] doorStatuses)
    {
        GameObject specialRoomPrefab = GetRoomPrefab("Special_Rooms");
        if (specialRoomPrefab == null) return;

        Vector3 existingPosition = GetExistingRoomPosition(position); // Get position of the room being replaced
        RemoveExistingRoom(position); // Remove the existing room

        GameObject specialRoom = dungeonGenerator.PlaceRoom(specialRoomPrefab, existingPosition, Quaternion.identity, parentTransform);

        if (specialRoom != null)
        {
            placedRooms[position] = specialRoom;

            if (specialRoom.TryGetComponent(out RoomBehaviour newRoom))
            {
                dungeonGenerator.UpdateRoom(specialRoom, doorStatuses);
                specialRoom.name = $"Special Room {position.x}-{position.y}";
            }
        }
    }

    private Vector3 GetExistingRoomPosition(Vector2Int position)
    {
        // Get the position of the room being replaced
        if (placedRooms.ContainsKey(position))
        {
            GameObject existingRoom = placedRooms[position];
            return existingRoom.transform.position; // Return its position
        }

        return Vector3.zero; // Default position if room doesn't exist
    }

    private void RemoveExistingRoom(Vector2Int position)
    {
        if (placedRooms.ContainsKey(position))
        {
            GameObject existingRoom = placedRooms[position];
            dungeonGenerator.DestroyRoom(existingRoom);
            placedRooms.Remove(position);
        }
    }

    private GameObject GetRoomPrefab(string folderName)
    {
        foreach (var rule in rooms)
        {
            if (rule.folderName == folderName)
            {
                GameObject[] loadedRooms = rule.LoadRooms();
                if (loadedRooms.Length > 0)
                {
                    return loadedRooms[Random.Range(0, loadedRooms.Length)];
                }
            }
        }

        return null;
    }

    private Rule GetRuleByFolder(string folderName)
    {
        foreach (var rule in rooms)
        {
            if (rule.folderName == folderName) return rule;
        }

        return null;
    }
}