using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static DungeonGenerator;

public class LargeRoomLogic
{
    private Cell[,] board;
    private Dictionary<Vector2Int, GameObject> placedRooms;
    private Vector2 offset;
    private Rule[] rooms;
    private Transform parentTransform;

    public DungeonGenerator dungeonGenerator;

    public LargeRoomLogic(Cell[,] board, Dictionary<Vector2Int, GameObject> placedRooms, Vector2 offset, Rule[] rooms, Transform parentTransform)
    {
        this.board = board;
        this.placedRooms = placedRooms;
        this.offset = offset;
        this.rooms = rooms;
        this.parentTransform = parentTransform;

        Debug.Log("LargeRoomLogic initialized.");
    }

    public void BacktrackForLargeRooms(Vector2Int size)
    {
        Debug.Log("Starting backtracking for large rooms...");

        for (int i = 1; i < size.x - 1; i++) // Avoid edges by starting at 1 and ending before size.x - 1
        {
            for (int j = 1; j < size.y - 1; j++) // Avoid edges similarly
            {
                //Debug.Log($"Evaluating cell ({i}, {j}) for large room placement.");
                if (CanReplaceWithLargeRoom(i, j))
                {
                    //Debug.Log($"Cell ({i}, {j}) is valid for large room placement.");
                    if (Random.value <= 0.25f) // 25% chance to replace
                    {
                        ReplaceWithLargeRoom(i, j);
                    }
                    else
                    {
                        //Debug.Log($"Random condition failed at ({i}, {j}). Large room not placed.");
                    }
                }
                else
                {
                    //Debug.Log($"Cell ({i}, {j}) cannot be replaced with a large room.");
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
            //Debug.Log($"All cells in the 2x2 block starting at ({x}, {y}) are visited.");

            // Check if any part of the 2x2 block contains a mandatory (boss or special) room
            if (IsObligatoryRoom(new Vector2Int(x, y)) ||
                IsObligatoryRoom(new Vector2Int(x + 1, y)) ||
                IsObligatoryRoom(new Vector2Int(x, y + 1)) ||
                IsObligatoryRoom(new Vector2Int(x + 1, y + 1)))
            {
                //Debug.Log($"Cell block ({x}, {y}) contains a mandatory room. Cannot replace.");
                return false; // Do not replace if any room is mandatory
            }

            // Check if any part of the 2x2 block is a dead end
            if (IsDeadEnd(x, y) || IsDeadEnd(x + 1, y) || IsDeadEnd(x, y + 1) || IsDeadEnd(x + 1, y + 1))
            {
                //Debug.Log($"Cell block ({x}, {y}) contains a dead end. Cannot replace.");
                return false; // Do not replace if any cell in the block is a dead end
            }

            return true;
        }

        //Debug.Log($"One or more cells in the 2x2 block starting at ({x}, {y}) are not visited.");
        return false;
    }

    private bool IsObligatoryRoom(Vector2Int position)
    {
        if (placedRooms.ContainsKey(position))
        {
            GameObject room = placedRooms[position];
            RoomBehaviour roomBehaviour = room.GetComponent<RoomBehaviour>();

            if (roomBehaviour != null)
            {
                //Debug.Log($"Checking room at position {position} for obligatory status.");
                foreach (var rule in rooms)
                {
                    // Check if the rule corresponds to the room instance
                    GameObject[] loadedRooms = rule.LoadRooms();
                    if (loadedRooms != null && System.Array.Exists(loadedRooms, r => r == room))
                    {
                        if (rule.obligatory)
                        {
                            //Debug.Log($"Room at {position} is marked as obligatory.");
                            return true;
                        }
                    }
                }
            }
            else
            {
                Debug.LogWarning($"RoomBehaviour component missing for room at {position}. Cannot determine obligatory status.");
            }
        }
        else
        {
            Debug.Log($"No room found at position {position}.");
        }

        //Debug.Log($"Room at {position} is not obligatory.");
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

        //Debug.Log($"Dead-end check for cell ({x}, {y}): {openCount} open directions.");
        return openCount == 1; // A dead end has only one open direction
    }

    private void ReplaceWithLargeRoom(int x, int y)
    {
        bool[] doorStatuses = GetMergedDoorStatuses(x, y);

        Debug.Log($"Replacing small rooms in the 2x2 block starting at ({x}, {y}) with a large room.");

        // Remove all rooms in the 2x2 block
        DestroyRoomObject(x, y);
        DestroyRoomObject(x + 1, y);
        DestroyRoomObject(x, y + 1);
        DestroyRoomObject(x + 1, y + 1);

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

        GameObject largeRoom = dungeonGenerator.PlaceRoom(largeRoomPrefab, position, Quaternion.identity, parentTransform);

        if (largeRoom != null)
        {
            var newRoom = largeRoom.GetComponent<RoomBehaviour>();
            if (newRoom != null)
            {
                dungeonGenerator.UpdateRoom(largeRoom, doorStatuses);
                largeRoom.name = $"Large Room {x}-{y}"; // Naming large room with X-Y
                //Debug.Log($"Large room successfully placed at ({x}, {y}) with door statuses: {string.Join(", ", doorStatuses)}.");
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
        //Debug.Log($"Merging door statuses for the 2x2 block starting at ({x}, {y}).");

        if (board[x, y].status[0]) doorStatuses[1] = true;
        if (board[x + 1, y].status[0]) doorStatuses[0] = true;

        if (board[x, y + 1].status[1]) doorStatuses[3] = true;
        if (board[x + 1, y + 1].status[1]) doorStatuses[2] = true;

        if (board[x, y].status[3]) doorStatuses[6] = true;
        if (board[x, y + 1].status[3]) doorStatuses[7] = true;

        if (board[x + 1, y].status[2]) doorStatuses[4] = true;
        if (board[x + 1, y + 1].status[2]) doorStatuses[5] = true;

        //Debug.Log($"Merged door statuses: {string.Join(", ", doorStatuses)}.");
        return doorStatuses;
    }

    private void DestroyRoomObject(Vector2Int position)
    {
        if (placedRooms.ContainsKey(position))
        {
            GameObject room = placedRooms[position];
            dungeonGenerator.DestroyRoom(room);
            placedRooms.Remove(position);
            //Debug.Log($"Room at {position} successfully removed.");
        }
        else
        {
            Debug.LogWarning($"No room found at {position} to remove.");
        }
    }

    private void DestroyRoomObject(int x, int y)
    {
        DestroyRoomObject(new Vector2Int(x, y));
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
                    //Debug.Log($"Loaded {largeRooms.Length} large room prefabs from 'Large_Rooms'.");
                    return largeRooms[Random.Range(0, largeRooms.Length)];
                }
            }
        }

        Debug.LogError("No large room prefab found in 'Large_Rooms'!");
        return null;
    }
}