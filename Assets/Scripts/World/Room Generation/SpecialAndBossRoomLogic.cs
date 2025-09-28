using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using static DungeonGenerator;

public class SpecialAndBossRoomLogic
{
    private Cell[,] board;
    private Rule[] rooms;
    private Transform parentTransform;
    private Vector2 offset;
    private Vector2Int startingRoomPosition;
    public DungeonGenerator dungeonGenerator; // This provides access to public placedRooms
    private Vector2Int preBossRoomPosition = new Vector2Int(-1, -1);

    public SpecialAndBossRoomLogic(Cell[,] board, Rule[] rooms, Transform parentTransform, Vector2 offset, Vector2Int startingRoomPosition)
    {
        this.board = board;
        this.rooms = rooms;
        this.parentTransform = parentTransform;
        this.offset = offset;
        this.startingRoomPosition = startingRoomPosition;
    }

    public void BacktrackForSpecialAndBossRooms(Vector2Int size)
    {
        bool bossRoomPlaced = false; // Ensure only one boss room is placed
        int itemRoomsPlaced = 0; // Count how many item rooms have been placed
        int maxItemRooms = 3; // Set a limit to the # of item rooms
        float ReducedOdds = 0f; // make recurrent item rooms less likely 

        Debug.Log("Starting backtracking for special and boss rooms...");

        for (int i = 0; i < size.x; i++)
        {
            for (int j = 0; j < size.y; j++)
            {
                Vector2Int position = new Vector2Int(i, j);
                Cell currentCell = board[i, j];

                // Skip starting room position explicitly
                if (position == startingRoomPosition)
                {
                    Debug.Log($"Skipping starting room at position {position}.");
                    continue;
                }

                if (IsDeadEnd(i, j))
                {
                    Debug.Log($"Dead-end found at {position}. Evaluating placement...");
                    if (!bossRoomPlaced && !IsObligatoryRoom(position))
                    {
                        PlaceRoom(position, currentCell.status, "Boss_Rooms", 2f, true);
                        bossRoomPlaced = true;

                        // Store the Pre-Boss Room position
                        preBossRoomPosition = FindConnectedRoom(position, currentCell.status);
                    }
                    else if(itemRoomsPlaced < maxItemRooms && currentCell.visited)
                    {// 80% chance for special room at dead-end
                        PlaceRoom(position, currentCell.status, "Special_Rooms", 0f, false);
                        itemRoomsPlaced += 1;
                    }
                    
                }
                else if (Random.value + ReducedOdds <= 0.33f && currentCell.visited && itemRoomsPlaced < maxItemRooms
                         && (position.x > 0 && position.y > 0) && !IsObligatoryRoom(position) && !HasNearbyItemRoom(position))
                {// 33% chance to place an item room if one has not been placed yet
                    Debug.Log($"Random chance met for placing special room at {position}.");
                    if (!IsObligatoryRoom(position))
                    {
                        PlaceRoom(position, currentCell.status, "Special_Rooms", 0f, false);
                        itemRoomsPlaced += 1;
                        ReducedOdds += 0.5f;
                    }
                }
                if (ReducedOdds > 0f || itemRoomsPlaced < 1) {ReducedOdds -= 0.1f;} //un-reduce the odds
            }
        }

        if (!bossRoomPlaced)
        {
            Debug.LogWarning("No boss room was placed. Ensure there are valid positions for placement.");
        }

        if (preBossRoomPosition != new Vector2Int(-1, -1) && !IsObligatoryRoom(preBossRoomPosition))
        {
            Debug.Log($"Final placement of Pre-Boss Room at {preBossRoomPosition}");
            PlaceRoom(preBossRoomPosition, board[preBossRoomPosition.x, preBossRoomPosition.y].status, "Fairy_Rooms", 0f, false);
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

        Debug.Log($"Dead-end check at cell ({x}, {y}): {openCount} open directions.");
        return openCount == 1; // A dead end has only one open direction
    }

    private bool IsObligatoryRoom(Vector2Int position)
    {
        if (dungeonGenerator.placedRooms.ContainsKey(position))
        {
            GameObject room = dungeonGenerator.placedRooms[position];
            RoomBehaviour roomBehaviour = room.GetComponent<RoomBehaviour>();

            if (roomBehaviour != null)
            {
                Debug.Log($"Checking obligatory status for room at {position}.");
                foreach (var rule in rooms)
                {
                    GameObject[] loadedRooms = rule.LoadRooms();

                    if (loadedRooms != null && System.Array.Exists(loadedRooms, r => r == room))
                    {
                        if (rule.obligatory || rule.folderName == "Boss_Rooms" || rule.folderName == "Fairy_Rooms")
                        {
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

        Debug.Log($"Room at {position} is NOT obligatory.");
        return false;
    }

   private void PlaceRoom(Vector2Int position, bool[] doorStatuses, string folderName, float enemySpawnWeight, bool isBossRoom = false)
{
    GameObject roomPrefab = GetRoomPrefab(folderName);
    if (roomPrefab == null)
    {
        Debug.LogError($"Failed to load room prefab from '{folderName}'.");
        return;
    }

    Vector3 existingPosition = GetExistingRoomPosition(position);
    RemoveExistingRoom(position);

    GameObject room = dungeonGenerator.PlaceRoom(roomPrefab, existingPosition, Quaternion.identity, dungeonGenerator.roomsObject.transform);

    if (room != null)
    {
        dungeonGenerator.placedRooms[position] = room;

        if (room.TryGetComponent(out RoomBehaviour newRoom))
        {
            newRoom.EnemySpawnWeight = enemySpawnWeight;
            newRoom.isBossRoom = isBossRoom;
            
            // Ensure obligatory status is correctly set
            if (folderName == "Boss_Rooms" || folderName == "Fairy_Rooms")
            {
                newRoom.isObligatory = true;
            }

            dungeonGenerator.UpdateRoom(room, doorStatuses);
            room.name = $"{(isBossRoom ? "Boss" : "Special")} Room {position.x}-{position.y}";

            Debug.Log($"{room.name} successfully placed at {position}.");

            if (isBossRoom)
            {
                Vector2Int connectedRoomPosition = FindConnectedRoom(position, doorStatuses);
                Debug.Log($"Boss room at {position} is connected to room at {connectedRoomPosition}");
            }
        }
        else
        {
            Debug.LogWarning("RoomBehaviour component missing on the room prefab.");
        }
    }
    else
    {
        Debug.LogError($"Failed to instantiate room at {position}.");
    }
}

    private Vector2Int FindConnectedRoom(Vector2Int bossRoomPos, bool[] doorStatuses)
    {
        // Adjusting direction order to match [Up, Down, Right, Left]
        Vector2Int[] directions = { new Vector2Int(0, -1), new Vector2Int(0, 1), new Vector2Int(1, 0), new Vector2Int(-1, 0) };

        for (int i = 0; i < doorStatuses.Length; i++)
        {
            if (doorStatuses[i]) // If a door is open in this direction
            {
                Vector2Int adjacentRoomPos = bossRoomPos + directions[i];

                if (dungeonGenerator.placedRooms.ContainsKey(adjacentRoomPos))
                {
                    return adjacentRoomPos;
                }
            }
        }

        Debug.LogWarning("No connected room found for boss room.");
        return bossRoomPos; // Fallback to itself if no valid connection is found
    }

    private Vector3 GetExistingRoomPosition(Vector2Int position)
    {
        // Get the position of the room being replaced
        if (dungeonGenerator.placedRooms.ContainsKey(position))
        {
            GameObject existingRoom = dungeonGenerator.placedRooms[position];
            return existingRoom.transform.position; // Return its position
        }

        Debug.LogWarning($"No room found at position {position}. Returning default position Vector3.zero.");
        return Vector3.zero; // Default position if room doesn't exist
    }

    private void RemoveExistingRoom(Vector2Int position)
    {
        if (dungeonGenerator.placedRooms.ContainsKey(position))
        {
            GameObject existingRoom = dungeonGenerator.placedRooms[position];
            dungeonGenerator.DestroyRoom(existingRoom);
            dungeonGenerator.placedRooms.Remove(position);
            Debug.Log($"Successfully removed existing room at {position}.");
        }
        else
        {
            Debug.LogWarning($"No room found at {position} to remove.");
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
                    Debug.Log($"Loaded {loadedRooms.Length} prefabs from '{folderName}'.");
                    return loadedRooms[Random.Range(0, loadedRooms.Length)];
                }
            }
        }

        Debug.LogError($"No prefabs found in folder '{folderName}'!");
        return null;
    }

    private bool HasNearbyItemRoom(Vector2Int position)
    {
        Vector2Int[] directions = { new Vector2Int(0, -1), new Vector2Int(0, 1), new Vector2Int(-1, 0), new Vector2Int(1, 0) };
        foreach (var dir in directions)
        {
            Vector2Int neighborPos = position + dir;
            if (dungeonGenerator.placedRooms.ContainsKey(neighborPos))
            {
                GameObject room = dungeonGenerator.placedRooms[neighborPos];
                if (room.name.Contains("Special Room")) // Check if it's an item room
                {
                    return true;
                }
            }
        }
        return false;
    }
}