using Mirror;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEngine.Events;
using System.Collections;

public class DungeonGenerator : NetworkBehaviour
{
    [System.Serializable]
    public class Cell
    {
        public bool visited = false;
        public bool[] status = new bool[4];
    }

    [System.Serializable]
    public class Rule
    {
        public string folderName; // Name of the folder within Resources/Rooms
        public Vector2Int minPosition;
        public Vector2Int maxPosition;
        public Vector2 roomSize;
        public bool obligatory;
        public bool hideFromInitialGeneration = false; // Toggle for initial generation exclusion

        public int ProbabilityOfSpawning(int x, int y, bool isInitialGeneration)
        {
            // If this is the initial generation and the folder is hidden, exclude it
            if (isInitialGeneration && hideFromInitialGeneration)
            {
                return 0; // Not eligible for spawning during initial generation
            }

            if (x >= minPosition.x && x <= maxPosition.x && y >= minPosition.y && y <= maxPosition.y)
            {
                return obligatory ? 2 : 1;
            }
            return 0;
        }

        public GameObject[] LoadRooms()
        {
            // Load all room prefabs from the specified folder within Resources/Rooms
            return Resources.LoadAll<GameObject>("Rooms/" + folderName);
        }
    }

    
    public Vector2Int size;
    public int startPos = 0;
    public Rule[] rooms;
    public Vector2 offset;
    public GameObject roomsObject;

    private Cell[,] board;
    public Dictionary<Vector2Int, GameObject> placedRooms = new Dictionary<Vector2Int, GameObject>();
    private MazeGenerator mazeGenerator;
    private LargeRoomLogic largeRoomLogic;
    private SpecialAndBossRoomLogic SpecialAndBossRoomLogic;

    [SerializeField] private UnityEvent dungeonGeneratedEvent;
    [SerializeField] private EnemySpawner es;

    void Start()
    {
        if (!isServer)
            return;

        mazeGenerator = new MazeGenerator(size);
        board = mazeGenerator.GenerateMaze(new Vector2Int(startPos, 0));
        Debug.Log("Number of visited cells: " + mazeGenerator.CountVisitedCells());

        GenerateDungeon();

        SpecialAndBossRoomLogic specialAndBossRoomLogic = new SpecialAndBossRoomLogic(board, rooms, transform, offset, new Vector2Int(startPos, 0));
        specialAndBossRoomLogic.dungeonGenerator = this;
        specialAndBossRoomLogic.BacktrackForSpecialAndBossRooms(size);

        //largeRoomLogic = new LargeRoomLogic(board, offset, rooms, transform, this);
        //largeRoomLogic.BacktrackForLargeRooms(size);
        dungeonGeneratedEvent?.Invoke();
    }

    public void GenerateDungeon()
    {
        if (board == null)
        {
            Debug.LogError("Board is not initialized!");
            return;
        }

        for (int i = 0; i < size.x; i++)
        {
            for (int j = 0; j < size.y; j++)
            {
                Cell currentCell = board[i, j];

                if (currentCell.visited)
                {
                    int randomRoom = -1;
                    List<int> availableRooms = new List<int>();

                    for (int k = 0; k < rooms.Length; k++)
                    {
                        // Pass 'true' for isInitialGeneration during initial generation
                        int p = rooms[k].ProbabilityOfSpawning(i, j, true);

                        if (p == 2)
                        {
                            randomRoom = k;
                            break;
                        }
                        else if (p == 1)
                        {
                            availableRooms.Add(k);
                        }
                    }

                    if (randomRoom == -1)
                    {
                        if (availableRooms.Count > 0)
                        {
                            randomRoom = availableRooms[Random.Range(0, availableRooms.Count)];
                        }
                        else
                        {
                            randomRoom = 0;
                        }
                    }

                    // Load room prefabs dynamically based on folder
                    GameObject[] loadedRooms = rooms[randomRoom].LoadRooms();
                    if (loadedRooms.Length > 0)
                    {
                        GameObject roomPrefab = loadedRooms[Random.Range(0, loadedRooms.Length)];
                        Vector3 position = CalculateRoomPosition(i, j, rooms[randomRoom]);
                        GameObject room = Instantiate(roomPrefab, position, Quaternion.identity, roomsObject.transform);

                        NetworkServer.Spawn(room);

                        if (room != null)
                        {
                            placedRooms[new Vector2Int(i, j)] = room;

                            var newRoom = room.GetComponent<RoomBehaviour>();
                            if (newRoom != null)
                            {
                                newRoom.dungeonGenerator = this;
                                UpdateRoom(room, currentCell.status);
                                newRoom.name += " " + i + "-" + j;
                            }
                            else
                            {
                                Debug.LogError("RoomBehaviour component missing on room prefab");
                            }
                        }
                        else
                        {
                            Debug.LogError("Failed to instantiate room");
                        }
                    }
                    else
                    {
                        Debug.LogError("No rooms found in folder: " + rooms[randomRoom].folderName);
                    }
                }
            }
        }

        //dungeonGeneratedEvent?.Invoke();
    }

    private Vector3 CalculateRoomPosition(int i, int j, Rule selectedRoom)
    {
        float xPosition = i * offset.x + selectedRoom.roomSize.x / 2;
        float zPosition = -j * offset.y - selectedRoom.roomSize.y / 2;

        return new Vector3(xPosition, 0, zPosition);
    }

    public GameObject PlaceRoom(GameObject roomPrefab, Vector3 existingPosition, Quaternion identity, Transform parent)
    {
        if(!isServer)
            return null;

        GameObject outRoom = Instantiate(roomPrefab, existingPosition, identity, parent);
        if (roomPrefab.TryGetComponent(out NetworkIdentity _))
        {
            NetworkServer.Spawn(outRoom);
        }
        else
        {
            Debug.LogError("Room object does not have a NetworkIdentity component.");
        }
        return outRoom;
    }

    public void DestroyRoom(GameObject roomObject)
    {
        if(!isServer)
            return;

        if (roomObject.TryGetComponent(out NetworkIdentity _))
        {
            NetworkServer.Destroy(roomObject);
        }
        else
        {
            Debug.LogError("Room object does not have a NetworkIdentity component.");
        }

        Destroy(roomObject);
    }

    public void UpdateRoom(GameObject room, bool[] statuses)
    {
        if (room == null)
        {
            Debug.LogError("Room object is null.");
            return;
        }

        if (!isServer)
            return;

        room.GetComponent<RoomBehaviour>().UpdateRoom(statuses);
        RPCUpdateRoom(room, statuses);
    }

    public void SpawnEnemies()
    {
        StartCoroutine(SpawnEnemiesAndMovePlayers());
    }

    private IEnumerator SpawnEnemiesAndMovePlayers()
    {
        yield return StartCoroutine(es.SpawnEnemies(placedRooms));
        yield return null;

        var spawnPoints = FindAnyObjectByType<SpawnPoints>();
        if (spawnPoints != null)
        {
            spawnPoints.MovePlayersToSpawns();
        }

    }

    public Vector2Int GetRoomPosition(GameObject go)
    {
        foreach (var room in placedRooms)
        {
            if (room.Value == go)
            {
                Debug.Log($"Room found at position: {room.Key}");
                return room.Key;
            }
        }
        Debug.Log("Room not found in placedRooms dictionary.");
        return new Vector2Int(-100,-100);
    }

#if UNITY_EDITOR

            public void EditorDestroyRooms()
    {
        foreach (var room in placedRooms)
        {
            DestroyImmediate(room.Value);
        }
        placedRooms.Clear();
        mazeGenerator = new MazeGenerator(size);
        board = mazeGenerator.GenerateMaze(new Vector2Int(startPos, 0));
    }

    public void EditorSpawnRooms()
    {
        EditorDestroyRooms();

        GenerateDungeon();

        SpecialAndBossRoomLogic specialAndBossRoomLogic = new SpecialAndBossRoomLogic(board, rooms, transform, offset, new Vector2Int(startPos, 0));
        specialAndBossRoomLogic.dungeonGenerator = this; // Pass the current DungeonGenerator instance
        specialAndBossRoomLogic.BacktrackForSpecialAndBossRooms(size);

        //largeRoomLogic = new LargeRoomLogic(board, offset, rooms, transform, this);
        //largeRoomLogic.BacktrackForLargeRooms(size);
    }
#endif

    [ClientRpc]
    private void RPCUpdateRoom(GameObject room, bool[] statuses)
    {
        if (room == null)
        {
            Debug.LogError("Room object is null.");
            return;
        }

        if (room.TryGetComponent(out RoomBehaviour r))
        {
            r.UpdateRoom(statuses);
        }
        else
        {
            Debug.LogError($"Room {room.name} object does not have a RoomBehaviour component.");
        }
    }

}

#if UNITY_EDITOR
[CustomEditor(typeof(DungeonGenerator))]
public class DungeonGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        DungeonGenerator dungeonGenerator = (DungeonGenerator)target;

        if (GUILayout.Button("Generate Dungeon"))
        {
            dungeonGenerator.EditorDestroyRooms();
            dungeonGenerator.EditorSpawnRooms();
        }

        if (GUILayout.Button("Destroy Rooms"))
        {
            dungeonGenerator.EditorDestroyRooms();
        }

    }
}

#endif