using System;
using System.Collections.Generic;
using UnityEngine;
using Unity.VisualScripting;
using Mirror;
using UnityEngine.AI;

#if UNITY_EDITOR
using UnityEditor;
#endif

[Serializable]
public class RoomBehaviour : NetworkBehaviour
{
    [System.Serializable]
    public class RoomElement
    {
        public GameObject wall;
        public GameObject door;
    }

    public float EnemySpawnWeight; //should be a value between 0 and 2

    public List<Enemy> EnemiesInRoom = new();

    public List<RoomElement> elements = new();
    public bool isObligatory;
    public bool isBossRoom = false;
    public bool isLargeRoom = false;
    public bool shouldStartOpen = false;

    private List<DoorController> activeDoors = new();
    public DungeonGenerator dungeonGenerator;

    [SyncVar][ReadOnly] public Vector2Int roomPosition;
    bool[] currentStatuses;

    private bool doorsOpen = false;

    public void UpdateRoom(bool[] status)
    {
        if (status.Length != elements.Count)
        {
            Debug.LogError("Status array length doesn't match the number of elements!");
            return;
        }

        FindDoors(transform);
        currentStatuses = status;


        for (int i = 0; i < elements.Count; i++)
        {
            elements[i].door.SetActive(status[i]);
            elements[i].wall.SetActive(!status[i]);

            if (!status[i])
            {
                foreach (var door in activeDoors)
                {
                    if (door == null)
                        continue;

                    if (door.gameObject == null)
                        continue;

                    if (elements[i].door == null)
                        continue;

                    if (door.gameObject.name == elements[i].door.name)
                    {
                        door.gameObject.SetActive(false);
                        activeDoors.Remove(door);
                        return;
                    }
                }

            }
        }

        //if (shouldStartOpen)
        //{
        //    RpcOpenDoors();
        //}
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        if (name.StartsWith("Starting") && GameManager.instance.level > 1)
        {
            if (isServer)
                RpcOpenDoors();
            else
                CmdOpenDoors();
        }
    }

    public void RemoveEnemy(Enemy target)
    {
        EnemiesInRoom.Remove(target);
        if (EnemiesInRoom.Count == 0)
        {
            RoomEnd();
        }
    }

    private void RoomEnd()
    {
        if (isBossRoom)
        {
            GameManager.instance.levelManager.SpawnPortal(this);
        }
        else
        {
            OpenDoors();
        }
    }

    public void OpenDoors()
    {
        if (!isServer)
        {
            Debug.LogError("Not server, cannot open doors");
            return;
        }
        else
        {
            RpcOpenDoors();
        }
    }

    public void OpenDoor(string dir)
    {
        Debug.Log("Opening door in direction: " + dir);
        if (!isServer)
        {
            return;
        }
        else
        {
            if (shouldStartOpen)
            {
                RpcOpenDoors();
            }
            else
            {
                RpcOpenDoor(dir);
            }
        }

    }

    public void CloseDoors()
    {
        if (!isServer)
        {
            return;
        }
        else
        {
            RpcCloseDoors();
        }
    }

    public void CloseDoor(string dir)
    {
        if (!isServer)
        {
        }
        else
        {
            RpcCloseDoor(dir);
        }
    }

    private void FindDoors(Transform t)
    {
        for (int i = 0; i < t.childCount; i++)
        {
            Transform child = t.GetChild(i);
            if (child.CompareTag("Door"))
            {
                child.gameObject.SetActive(true);
                if (child.GetComponent<DoorController>() == null)
                {
                    activeDoors.Add(child.AddComponent<DoorController>());
                    child.AddComponent<NavMeshObstacle>().carving = false;
                    return;
                }
                activeDoors.Add(child.GetComponent<DoorController>());
            }
            else
            {
                FindDoors(child);
            }

        }
    }

    private void OpenAdjacentDoor(string dirString)
    {
        Vector2Int dir = new();
        int dirIndex = -1;
        Func<string> invalidValue = () => { Debug.LogError($"Invalid direction string {dirString}"); return "Invalid"; };
        string adjacentDir = dirString.Split(" ")[0] switch
        {
            "Up" => "Down",
            "Down" => "Up",
            "Right" => "Left",
            "Left" => "Right",
            _ => invalidValue()
        };

        if (dirString == "Up")
        {
            dir = new Vector2Int(0, -1);
            dirIndex = 0;
        }
        else if (dirString == "Down")
        {
            dir = new Vector2Int(0, 1);
            dirIndex = 1;
        }
        else if (dirString == "Right")
        {
            dir = new Vector2Int(1, 0);
            dirIndex = 2;
        }
        else if (dirString == "Left")
        {
            dir = new Vector2Int(-1, 0);
            dirIndex = 3;
        }
        else
        {
            OpenAdjacentDoor(dirString.Split(" ")[0], dirString.Split(" ")[1]);
            return;
        }

        if (currentStatuses == null)
        {
            Debug.LogError("Current statuses are null");
            return;
        }

        if (currentStatuses[dirIndex]) // If a door is open in this direction
        {
            Vector2Int adjacentRoomPos = roomPosition;
            if (adjacentRoomPos != null)
                adjacentRoomPos += dir;
            else
                return;

            if (dungeonGenerator.placedRooms.ContainsKey(adjacentRoomPos) && !dungeonGenerator.placedRooms[adjacentRoomPos].GetComponent<RoomBehaviour>().isLargeRoom)
            {
                dungeonGenerator.placedRooms[adjacentRoomPos].GetComponent<RoomBehaviour>().OpenDoor(adjacentDir);
                Debug.Log($"[RoomBehaviour] Opening door {adjacentDir} in room {dungeonGenerator.placedRooms[adjacentRoomPos]}");
            }
            else
            {
                // Accounts for large rooms not taking all the positions of the room
                if (!isLargeRoom)
                {
                    OpenAdjacentLargeRoom(adjacentDir, roomPosition);
                }
                else
                {
                    OpenAdjacentLargeRoom(adjacentDir, adjacentRoomPos);
                }
            }
        }
        else
        {
            Debug.LogError($"[RoomBehaviour] No adjacent room found for {adjacentDir} in room {roomPosition}");
            return;
        }
    }

    private void OpenAdjacentLargeRoom(string adjacentDir, Vector2Int startPos)
    {
        switch (adjacentDir)
        {
            case "Up":
                if (dungeonGenerator.placedRooms.ContainsKey(startPos + new Vector2Int(0, 1)))
                {
                    dungeonGenerator.placedRooms[startPos + new Vector2Int(0, 1)].GetComponent<RoomBehaviour>().OpenDoor(adjacentDir + " " + "Left");
                    Debug.Log($"[LargeRoomBehaviour] Opening door {adjacentDir} Left in room {dungeonGenerator.placedRooms[startPos + new Vector2Int(0, 1)]}");
                }
                else if (dungeonGenerator.placedRooms.ContainsKey(startPos + new Vector2Int(-1, 1)))
                {
                    dungeonGenerator.placedRooms[startPos + new Vector2Int(-1, 1)].GetComponent<RoomBehaviour>().OpenDoor(adjacentDir + " " + "Right");
                    Debug.Log($"[LargeRoomBehaviour] Opening door {adjacentDir} Right in room {dungeonGenerator.placedRooms[startPos + new Vector2Int(-1, 1)]}");
                }
                else
                {
                    Debug.LogError($"[LargeRoomBehaviour] No adjacent room found for {adjacentDir} in room {startPos}");
                    return;
                }
                break;
            case "Down":
                if (dungeonGenerator.placedRooms.ContainsKey(startPos + new Vector2Int(0, -2)))
                {
                    dungeonGenerator.placedRooms[startPos + new Vector2Int(0, -2)].GetComponent<RoomBehaviour>().OpenDoor(adjacentDir + " " + "Left");
                    Debug.Log($"[LargeRoomBehaviour] Opening door {adjacentDir} Left in room {dungeonGenerator.placedRooms[startPos + new Vector2Int(0, -2)]}");
                }
                else if (dungeonGenerator.placedRooms.ContainsKey(startPos + new Vector2Int(-1, -2)))
                {
                    dungeonGenerator.placedRooms[startPos + new Vector2Int(-1, -2)].GetComponent<RoomBehaviour>().OpenDoor(adjacentDir + " " + "Right");
                    Debug.Log($"[LargeRoomBehaviour] Opening door {adjacentDir} Right in room {dungeonGenerator.placedRooms[startPos + new Vector2Int(-1, -2)]}");
                }
                else
                {
                    Debug.LogError($"[LargeRoomBehaviour] No adjacent room found for {adjacentDir} in room {startPos}");
                    return;
                }
                break;
            case "Right":
                if (dungeonGenerator.placedRooms.ContainsKey(startPos + new Vector2Int(-2, 0)))
                {
                    dungeonGenerator.placedRooms[startPos + new Vector2Int(-2, 0)].GetComponent<RoomBehaviour>().OpenDoor(adjacentDir + " " + "Up");
                    Debug.Log($"[LargeRoomBehaviour] Opening door {adjacentDir} Up in room {dungeonGenerator.placedRooms[startPos + new Vector2Int(-2, 0)]}");
                }
                else if (dungeonGenerator.placedRooms.ContainsKey(startPos + new Vector2Int(-2, -1)))
                {
                    dungeonGenerator.placedRooms[startPos + new Vector2Int(-2, -1)].GetComponent<RoomBehaviour>().OpenDoor(adjacentDir + " " + "Down");
                    Debug.Log($"[LargeRoomBehaviour] Opening door {adjacentDir} Down in room {dungeonGenerator.placedRooms[startPos + new Vector2Int(-2, -1)]}");
                }
                else
                {
                    Debug.LogError($"[LargeRoomBehaviour] No adjacent room found for {adjacentDir} in room {startPos}");
                    return;
                }
                break;
            case "Left":
                if (dungeonGenerator.placedRooms.ContainsKey(startPos + new Vector2Int(1, 0)))
                {
                    dungeonGenerator.placedRooms[startPos + new Vector2Int(1, 0)].GetComponent<RoomBehaviour>().OpenDoor(adjacentDir + " " + "Up");
                    Debug.Log($"[LargeRoomBehaviour] Opening door {adjacentDir} Up in room {dungeonGenerator.placedRooms[startPos + new Vector2Int(1, 0)]}");
                }
                else if (dungeonGenerator.placedRooms.ContainsKey(startPos + new Vector2Int(1, -1)))
                {
                    dungeonGenerator.placedRooms[startPos + new Vector2Int(1, -1)].GetComponent<RoomBehaviour>().OpenDoor(adjacentDir + " " + "Down");
                    Debug.Log($"[LargeRoomBehaviour] Opening door {adjacentDir} Down in room {dungeonGenerator.placedRooms[startPos + new Vector2Int(1, -1)]}");
                }
                else
                {
                    Debug.LogError($"[LargeRoomBehaviour] No adjacent room found for {adjacentDir} in room {startPos}");
                    return;
                }
                break;
            default:
                Debug.LogError($"[LargeRoomBehaviour] No adjacent room found for {adjacentDir} in room {startPos}");
                return;
                break;
        }
    }

    private void OpenAdjacentDoor(string side, string relativeLocation)
    {
        string dirString = side + " " + relativeLocation;

        if (!isLargeRoom)
            return;

        Vector2Int dir = new();
        int dirIndex = -1;
        Func<string> invalidValue = () => { Debug.LogError($"Invalid direction string {side}"); return "Invalid"; };

        string adjacentDir = side switch
        {
            "Up" => "Down",
            "Down" => "Up",
            "Right" => "Left",
            "Left" => "Right",
            _ => invalidValue()
        };

        switch (dirString)
        {
            case "Up Left":
                dir = new Vector2Int(0, -1);
                dirIndex = 1;
                break;
            case "Up Right":
                dir = new Vector2Int(1, -1);
                dirIndex = 0;
                break;
            case "Down Left":
                dir = new Vector2Int(0, 2);
                dirIndex = 3;
                break;
            case "Down Right":
                dir = new Vector2Int(1, 2);
                dirIndex = 2;
                break;
            case "Right Up":
                dir = new Vector2Int(2, 0);
                dirIndex = 4;
                break;
            case "Right Down":
                dir = new Vector2Int(2, 1);
                dirIndex = 5;
                break;
            case "Left Up":
                dir = new Vector2Int(-1, 0);
                dirIndex = 6;
                break;
            case "Left Down":
                dir = new Vector2Int(-1, 1);
                dirIndex = 7;
                break;
            default:
                Debug.LogError($"Invalid direction string: {dirString} comprised of \"{side}\" and \"{relativeLocation}\"");
                return;
        }

        if (currentStatuses == null)
            return;

        if (currentStatuses[dirIndex]) // If a door is open in this direction
        {
            Vector2Int adjacentRoomPos = roomPosition;
            if (adjacentRoomPos != null)
                adjacentRoomPos += dir;
            else
                return;

            OpenAdjacentDoor(adjacentDir);
        }
    }


    private void OpenAdjacentDoors()
    {
        if (!isLargeRoom)
        {
            foreach (var door in activeDoors)
            {
                if (door == null || door.gameObject == null)
                    continue;

                string dir = door.gameObject.transform.parent.name.Split(" ")[0];
                OpenAdjacentDoor(dir);
                Debug.Log($"Opening adjacent door to {door.gameObject.transform.parent.name} in direction {dir}");
            }
        }
        else
        {
            // Large room - must open from all subpositions
            Vector2Int[] offsets = new Vector2Int[]
            {
            new Vector2Int(0,0), // main position
            new Vector2Int(1,0),
            new Vector2Int(0,1),
            new Vector2Int(1,1)
            };

            foreach (var offset in offsets)
            {
                foreach (var door in activeDoors)
                {
                    if (door == null || door.gameObject == null)
                        continue;

                    string[] splitName = door.gameObject.transform.parent.name.Split(' ');

                    if (splitName.Length < 2)
                        continue;

                    string side = splitName[0];
                    string secondary = splitName[1];

                    Vector2Int savedPosition = roomPosition;

                    // temporarily pretend the room is at offset
                    roomPosition = savedPosition + offset;

                    OpenAdjacentDoor(side, secondary);

                    roomPosition = savedPosition; // restore real position
                }
            }
        }
    }


    private void Start()
    {
        if (!isServer)
            return;

        Debug.Log("RoomBehaviour started for: " + gameObject.name);

        if (dungeonGenerator == null)
            dungeonGenerator = FindFirstObjectByType<DungeonGenerator>();
        if (dungeonGenerator == null)
            Debug.LogError("DungeonGenerator not found in the scene!");


        roomPosition = dungeonGenerator.GetRoomPosition(gameObject);
        Debug.Log("Room position set to: " + roomPosition);

    }

    /*
     * 
     * 
     * 
     * Commands
     * 
     * 
     * 
     */
    [Command(requiresAuthority = false)]
    public void CmdOpenDoors()
    {
        RpcOpenDoors();
    }

    /*
     * 
     * 
     * 
     * RPCs
     * 
     * 
     * 
     */


    [ClientRpc]
    public void RpcOpenDoors()
    {
        if (doorsOpen)
            return;

        doorsOpen = true;

        foreach (var door in activeDoors)
        {
            if (door == null || door.gameObject == null)
            {
                Debug.LogError("Door is null or inactive");
                continue;
            }
            Debug.Log("Opening door: " + door.gameObject.name + " in " + name);
            door.OpenDoor();
        }
        Debug.Log($"Opened {activeDoors.Count} doors");
        OpenAdjacentDoors();
        //StartCoroutine(OpenDoorsEnum());
    }

    [ClientRpc]
    public void RpcCloseDoors()
    {
        foreach (var door in activeDoors)
        {
            if (door == null)
                continue;
            door.CloseDoor();
        }
    }


    [ClientRpc]
    public void RpcOpenDoor(string dir)
    {
        foreach (var door in activeDoors)
        {
            if (door == null)
                continue;

            string parentName = door.gameObject.transform.parent.name;

            string[] nameParts = parentName.Split(' ');

            if (nameParts.Length == 0)
                continue;

            string baseDirection = nameParts[0];

            string extendedDirection = nameParts.Length >= 2 ? baseDirection + " " + nameParts[1] : baseDirection;

            if ((baseDirection == dir || extendedDirection.StartsWith(dir)) && !door.opened)
            {
                door.OpenDoor();
                OpenAdjacentDoor(dir);
                return;
            }
        }
    }


    [ClientRpc]
    public void RpcCloseDoor(string dir)
    {
        foreach (var door in activeDoors)
        {
            if (door == null)
                continue;

            if (door.gameObject.transform.parent.name.Contains(dir) && door.opened)
            {
                door.CloseDoor();
                return;
            }
        }
    }

    [Command(requiresAuthority = false)]
    public void CmdSetLocation()
    {
        roomPosition = dungeonGenerator.GetRoomPosition(gameObject);
        Debug.Log("Room position set to: " + roomPosition);
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(RoomBehaviour))]
public class RoomBehaviourEditor : Editor
{
    private string dir = "Up";
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        RoomBehaviour roomBehaviour = (RoomBehaviour)target;

        // Add a string field for dir
        dir = EditorGUILayout.TextField("Direction", dir);

        if (GUILayout.Button("Open Doors"))
        {
            roomBehaviour.OpenDoors();
        }

        if (GUILayout.Button("Close Doors"))
        {
            roomBehaviour.CloseDoors();
        }

        if (GUILayout.Button("Open Door"))
        {
            roomBehaviour.OpenDoor(dir);
        }

        if (GUILayout.Button("Close Door"))
        {
            roomBehaviour.CloseDoor(dir);
        }
    }
}
#endif