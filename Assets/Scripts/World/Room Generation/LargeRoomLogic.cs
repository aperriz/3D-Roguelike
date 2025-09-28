using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static DungeonGenerator;

public class LargeRoomLogic
{
    private Cell[,] board;
    private Vector2 offset;
    private Rule[] rooms;
    private Transform parentTransform;

    public DungeonGenerator dungeonGenerator;

    public LargeRoomLogic(Cell[,] board, Vector2 offset, Rule[] rooms, Transform parentTransform, DungeonGenerator dungeonGenerator)
    {
        this.board = board;
        this.offset = offset;
        this.rooms = rooms;
        this.parentTransform = parentTransform;
        this.dungeonGenerator = dungeonGenerator;

        Debug.Log("LargeRoomLogic initialized.");
    }

    public void BacktrackForLargeRooms(Vector2Int size)
    {
        Debug.Log("Starting backtracking for large rooms...");

        for (int i = 1; i < size.x - 1; i++) // Avoid edges by starting at 1 and ending before size.x - 1
        {
            for (int j = 1; j < size.y - 1; j++) // Avoid edges similarly
            {
                if (CanReplaceWithLargeRoom(i, j))
                {
                    if (Random.value <= 0.25f) // 25% chance to replace
                    {
                        ReplaceWithLargeRoom(i, j);
                    }
                }
            }
        }
    }

    private bool CanReplaceWithLargeRoom(int x, int y)
    {
        // Ensure all 2x2 cells are visited
        if (board[x, y].visited && board[x + 1, y].visited &&
            board[x, y + 1].visited && board[x + 1, y + 1].visited)
        {
            // Check if any part of the 2x2 block contains a mandatory (boss, pre-boss, or special) room
            if (IsObligatoryRoom(new Vector2Int(x, y)) ||
                IsObligatoryRoom(new Vector2Int(x + 1, y)) ||
                IsObligatoryRoom(new Vector2Int(x, y + 1)) ||
                IsObligatoryRoom(new Vector2Int(x + 1, y + 1)))
            {
                Debug.LogWarning($"Skipping large room placement at ({x}, {y}) due to obligatory room presence.");
                return false; // Do not replace if any room is mandatory
            }

            // Check if any part of the 2x2 block is a dead-end or adjacent to one
            if (IsDeadEnd(x, y) || IsDeadEnd(x + 1, y) ||
                IsDeadEnd(x, y + 1) || IsDeadEnd(x + 1, y + 1) ||
                IsAdjacentToDeadEnd(x, y) || IsAdjacentToDeadEnd(x + 1, y) ||
                IsAdjacentToDeadEnd(x, y + 1) || IsAdjacentToDeadEnd(x + 1, y + 1))
            {
                Debug.LogWarning($"Skipping large room placement at ({x}, {y}) due to dead-end proximity.");
                return false; // Do not replace if any cell in the block is a dead end or near one
            }

            return true;
        }

        return false;
    }

    private bool IsObligatoryRoom(Vector2Int position)
    {
        if (dungeonGenerator.placedRooms.ContainsKey(position))
        {
            GameObject room = dungeonGenerator.placedRooms[position];
            RoomBehaviour roomBehaviour = room.GetComponent<RoomBehaviour>();

            if (roomBehaviour != null)
            {
                foreach (var rule in rooms)
                {
                    // Check if the rule corresponds to the room instance
                    GameObject[] loadedRooms = rule.LoadRooms();
                    if (loadedRooms != null && System.Array.Exists(loadedRooms, r => r == room))
                    {
                        if (rule.obligatory)
                        {
                            return true;
                        }
                    }
                }
            }
            else
            {
                Debug.LogWarning($"RoomBehaviour component missing for room at position {position}. Cannot determine obligatory status.");
            }
        }

        return false;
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

    private bool IsAdjacentToDeadEnd(int x, int y)
    {
        Vector2Int[] adjacentPositions = {
        new Vector2Int(x, y - 1), // Up
        new Vector2Int(x, y + 1), // Down
        new Vector2Int(x + 1, y), // Right
        new Vector2Int(x - 1, y)  // Left
    };

        foreach (Vector2Int pos in adjacentPositions)
        {
            if (pos.x >= 0 && pos.x < board.GetLength(0) && pos.y >= 0 && pos.y < board.GetLength(1))
            {
                if (IsDeadEnd(pos.x, pos.y))
                {
                    return true; // Found a dead-end room nearby
                }
            }
        }

        return false;
    }

    private void ReplaceWithLargeRoom(int x, int y)
    {
        bool[] doorStatuses = GetMergedDoorStatuses(x, y);

        Debug.Log($"Replacing small rooms in the 2x2 block starting at ({x}, {y}) with a large room.");

        // Remove all rooms in the 2x2 block
        RemoveRoom(new Vector2Int(x, y));
        RemoveRoom(new Vector2Int(x + 1, y));
        RemoveRoom(new Vector2Int(x, y + 1));
        RemoveRoom(new Vector2Int(x + 1, y + 1));

        // Mark the cells as unvisited (to account for the large room placement)
        board[x, y].visited = false;
        board[x + 1, y].visited = false;
        board[x, y + 1].visited = false;
        board[x + 1, y + 1].visited = false;

        Vector3 position = new Vector3(
            (x * offset.x) + 21.25f, // Center position of 2x2 block
            0,
            -(y * offset.y) - 21.25f
        );

        GameObject largeRoomPrefab = GetLargeRoomPrefab();
        if (largeRoomPrefab == null)
        {
            Debug.LogError("No large room prefab found in 'Large_Rooms'!");
            return;
        }

        GameObject largeRoom = dungeonGenerator.PlaceRoom(largeRoomPrefab, position, Quaternion.identity, dungeonGenerator.roomsObject.transform);

        if (largeRoom != null)
        {
            var newRoom = largeRoom.GetComponent<RoomBehaviour>();
            if (newRoom != null)
            {
                dungeonGenerator.UpdateRoom(largeRoom, doorStatuses);
                largeRoom.name = $"Large Room {x}-{y}"; // Naming large room with X-Y

                // Add the new large room to DungeonGenerator's placedRooms dictionary
                dungeonGenerator.placedRooms[new Vector2Int(x, y)] = largeRoom;

                Debug.Log($"Large room successfully placed at ({x}, {y}) with door statuses: {string.Join(", ", doorStatuses)}.");
            }
            else
            {
                Debug.LogError("RoomBehaviour component missing on large room prefab.");
            }
        }
        else
        {
            Debug.LogError($"Failed to instantiate large room at ({x}, {y}).");
        }
    }

    private bool[] GetMergedDoorStatuses(int x, int y)
    {
        bool[] doorStatuses = new bool[8];

        if (board[x, y].status[0]) doorStatuses[1] = true;
        if (board[x + 1, y].status[0]) doorStatuses[0] = true;

        if (board[x, y + 1].status[1]) doorStatuses[3] = true;
        if (board[x + 1, y + 1].status[1]) doorStatuses[2] = true;

        if (board[x, y].status[3]) doorStatuses[6] = true;
        if (board[x, y + 1].status[3]) doorStatuses[7] = true;

        if (board[x + 1, y].status[2]) doorStatuses[4] = true;
        if (board[x + 1, y + 1].status[2]) doorStatuses[5] = true;

        return doorStatuses;
    }

    private void RemoveRoom(Vector2Int position)
    {
        if (dungeonGenerator.placedRooms.ContainsKey(position))
        {
            GameObject room = dungeonGenerator.placedRooms[position];
            dungeonGenerator.DestroyRoom(room);
            dungeonGenerator.placedRooms.Remove(position);
        }
    }

    private GameObject GetLargeRoomPrefab()
    {
        foreach (var rule in rooms)
        {
            if (rule.folderName == "Large_Rooms") // Dynamically load from "Large_Rooms" folder
            {
                GameObject[] largeRooms = rule.LoadRooms();
                if (largeRooms.Length > 0)
                {
                    return largeRooms[Random.Range(0, largeRooms.Length)];
                }
            }
        }

        Debug.LogError("No large room prefab found in 'Large_Rooms'!");
        return null;
    }
}