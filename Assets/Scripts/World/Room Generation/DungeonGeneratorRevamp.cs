//using JetBrains.Annotations;
//using System.Collections.Generic;
//using System.Linq;
//using UnityEngine;

//public class DungeonGeneratorRevamp : MonoBehaviour
//{

//    private enum RoomDirection
//    {
//        Up,
//        Down,
//        Left,
//        Right,
//        UpLeft,
//        UpRight,
//        DownLeft,
//        DownRight,
//        Unavailable
//    }

//    public List<RoomObject> rooms;

//    public RoomObject bossRoom, startRoom;

//    public char[,] cellMap;

//    public float cellSize;

//    public int dungeonXSize;
//    public int dungeonYSize;

//    [SerializeField] private GameObject cellObject, markerObject, invalidObject;

//    private void PlaceRoom(RoomObject room)
//    {
//        int xPos = Random.Range(0, dungeonXSize);
//        int yPos = Random.Range(0, dungeonYSize);

//        if (CheckIfRoomFits(room, xPos, yPos) != RoomDirection.Unavailable)
//        {
//            FillCells(room, xPos, yPos, CheckIfRoomFits(room, xPos, yPos));
//            if (room.xSize == 1 && room.ySize == 1)
//            {
//                GameObject roomObj = Instantiate(room.roomPrefab, new Vector3(xPos * cellSize, 0, yPos * -cellSize), Quaternion.identity, transform);
//                roomObj.name = $"[{yPos}, {xPos}]";
//            }
//            else
//            {
//                List<Vector3> positions = new();

//                for (int i = 0; i < room.ySize; i++)
//                {
//                    for (int j = 0; j < room.xSize; j++)
//                    {
//                        positions.Add(new Vector3((xPos + j) * cellSize, 0, (yPos + i) * -cellSize));
//                    }
//                }

//                Vector3 roomCenter = positions.Aggregate((acc, cur) => acc + cur) / positions.Count;
//                Instantiate(room.roomPrefab, roomCenter, Quaternion.identity, transform);
//            }
//        }
//        else
//        {
//            Debug.Log("Room does not fit");
//        }
//    }

//    public bool GenerateRoom()
//    {
//        RoomObject randomRoom = rooms[Random.Range(0, rooms.Count)];
//        int roomAttempts = 0;
//        int maxAttempts = 10;

//        while (roomAttempts < maxAttempts)
//        {
//            if (randomRoom == bossRoom || randomRoom == startRoom)
//            {
//                rooms.Remove(randomRoom);
//                return false;
//            }

//            int randomX = Random.Range(0, dungeonXSize);
//            int randomY = Random.Range(0, dungeonYSize);
//            int xDir = 0, yDir = 0;

//            if (cellMap[randomY, randomX] == 'X')
//            {
//                roomAttempts++;
//                continue;
//            }

//            RoomDirection roomDirection = CheckIfRoomFits(randomRoom, randomX, randomY);


//            switch (roomDirection)
//            {
//                case RoomDirection.Up:
//                    //Debug.Log("Room fits up");
//                    yDir = -1;
//                    break;
//                case RoomDirection.Down:
//                    yDir = 1;
//                    //Debug.Log("Room fits down");
//                    break;
//                case RoomDirection.Left:
//                    xDir = 1;
//                    //Debug.Log("Room fits left");
//                    break;
//                case RoomDirection.Right:
//                    xDir = -1;
//                    //Debug.Log("Room fits right");
//                    break;
//                case RoomDirection.UpLeft:
//                    xDir = -1;
//                    yDir = 1;
//                    //Debug.Log("Room fits up left");
//                    break;
//                case RoomDirection.UpRight:
//                    xDir = 1;
//                    yDir = 1;
//                    //Debug.Log("Room fits up right");
//                    break;
//                case RoomDirection.DownLeft:
//                    xDir = -1;
//                    yDir = -1;
//                    //Debug.Log("Room fits down left");
//                    break;
//                case RoomDirection.DownRight:
//                    xDir = 1;
//                    yDir = -1;
//                    //Debug.Log("Room fits down right");
//                    break;
//            }

//            if (roomDirection != RoomDirection.Unavailable)
//            {
//                if (randomRoom.xSize != 1 || randomRoom.ySize != 1)
//                {
//                    Debug.Log("Placing room at " + randomY + ", " + randomX + $" with size {randomRoom.ySize}x{randomRoom.xSize} with direction {roomDirection.ToString()}");
//                }

//                FillCells(randomRoom, randomX, randomY, roomDirection);
//                roomAttempts = 0;

//                if (randomRoom.xSize == 1 && randomRoom.ySize == 1)
//                {
//                    GameObject room = Instantiate(randomRoom.roomPrefab, new Vector3(randomX * cellSize, 0, randomY * -cellSize), Quaternion.identity, transform);
//                    room.name = $"[{randomY}, {randomX}]";
//                }
//                else
//                {
//                    List<Vector3> positions = new();

//                    for (int i = 0; i < randomRoom.ySize; i++)
//                    {
//                        for (int j = 0; j < randomRoom.xSize; j++)
//                        {
//                            positions.Add(new Vector3((randomX + j) * cellSize, 0, (randomY + i) * -cellSize));
//                        }
//                    }

//                    Vector3 roomCenter = positions.Aggregate((acc, cur) => acc + cur) / positions.Count;
//                    Instantiate(randomRoom.roomPrefab, roomCenter, Quaternion.identity, transform);
//                }



//                return true;

//            }
//            else
//            {
//                roomAttempts++;
//            }
//        }
//        return false;

//    }

//    public void GenerateDungeon()
//    {

//        Clear();
//        SelectOffLimits();
//        GenerateDungonRooms();
//    }

//    public void GenerateGrid()
//    {
//        for (int i = 0; i < dungeonXSize; i++)
//        {
//            for (int j = 0; j < dungeonYSize; j++)
//            {
//                Instantiate(cellObject, new Vector3(i * cellSize, 0, j * -cellSize), Quaternion.identity, transform);
//                //cellMap[i, j] = 'O';
//            }
//        }
//    }

//    public void PrintCellMap()
//    {
//        string msg = "";
//        for (int i = 0; i < dungeonYSize; i++)
//        {
//            for (int j = 0; j < dungeonXSize; j++)
//            {
//                msg += cellMap[i, j];
//                msg += "\t";
//            }
//            msg += "\n";
//        }

//        Debug.Log(msg);
//    }
//    public void Clear()
//    {
//        cellMap = new char[dungeonYSize, dungeonXSize];
//        for (int i = 0; i < transform.childCount; i++)
//        {
//#if UNITY_EDITOR
//            DestroyImmediate(transform.GetChild(i).gameObject);
//#else
//            Destroy(transform.GetChild(i).gameObject);
//#endif
//        }
//    }

//    public void SelectOffLimits()
//    {
//        if (cellMap == null)
//        {
//            cellMap = new char[dungeonYSize, dungeonXSize];
//        }

//        int cells = dungeonXSize * dungeonYSize;

//        if (cells == 0)
//        {
//            Debug.LogError("Dungeon size is 0");
//            return;
//        }

//        int offLimits = Mathf.FloorToInt(cells * Random.Range(0.2f, 0.40f));

//        for (int i = 0; i < offLimits; i++)
//        {
//            int x = Random.Range(0, dungeonXSize);
//            int y = Random.Range(0, dungeonYSize);

//            if (cellMap[y, x] == 'X')
//            {
//                i--;
//                continue;
//            }

//            cellMap[y, x] = 'X';
//            var m = Instantiate(invalidObject, new Vector3(x * cellSize, 0, y * -cellSize), Quaternion.identity, transform);
//            m.name = $"[{y}, {x}]";
//        }
//        PrintCellMap();
//    }

//    private void GenerateDungonRooms()
//    {
//        PlaceRoom(startRoom);
//        PlaceRoom(bossRoom);

//        if (rooms.Count == 0)
//        {
//            Debug.LogError("No rooms to spawn");
//            return;
//        }

//        //Attempts at spawning different rooms
//        int spawnAttempts = 0;

//        //Max for either attempts
//        int maxAttempts = 10;

//        while (spawnAttempts < maxAttempts)
//        {
//            if (!GenerateRoom())
//            {
//                spawnAttempts++;
//            }
//        }

//    }

//    private RoomDirection CheckIfRoomFits(RoomObject room, int xPos, int yPos)
//    {
//        HashSet<RoomDirection> availbleRoomDirections = new();

//        Debug.Log($"Checking if room fits DownRight");
//        if (CheckArea(room, xPos, yPos, RoomDirection.Down, RoomDirection.Right))
//        {
//            availbleRoomDirections.Add(RoomDirection.DownRight);
//        }

//        Debug.Log($"Checking if room fits DownLeft");

//        if (CheckArea(room, xPos, yPos, RoomDirection.Down, RoomDirection.Left))
//        {
//            availbleRoomDirections.Add(RoomDirection.DownLeft);
//        }


//        Debug.Log($"Checking if room fits UpRight");

//        if (CheckArea(room, xPos, yPos, RoomDirection.Up, RoomDirection.Right))
//        {
//            availbleRoomDirections.Add(RoomDirection.UpRight);
//        }


//        Debug.Log($"Checking if room fits UpLeft");

//        if (CheckArea(room, xPos, yPos, RoomDirection.Up, RoomDirection.Left))
//        {
//            availbleRoomDirections.Add(RoomDirection.UpLeft);
//        }


//        if (availbleRoomDirections.Count > 0)
//        {
//            //Debug.Log($"Room fits in {availbleRoomDirections.Count} places");
//            return availbleRoomDirections.ElementAt(Random.Range(0, availbleRoomDirections.Count - 1));
//        }

//        Debug.Log("Room does not fit");
//        return RoomDirection.Unavailable;
//    }

//    private bool CheckArea(RoomObject room, int xPos, int yPos, RoomDirection rd1, RoomDirection rd2)
//    {
//        int xDir = rd2 == RoomDirection.Right ? 1 : -1;
//        int yDir = rd1 == RoomDirection.Up ? -1 : 1;

//        string msg = "";

//        for (int i = 0; i < room.ySize; i++)
//        {
//            for (int j = 0; j < room.xSize; j++)
//            {
//                msg += $"[{xPos + j * xDir}, {yPos + i * yDir}] = {cellMap[xPos+j*xDir, yPos + i * yDir]}\n";
//                if (yPos + i >= dungeonYSize || xPos + j >= dungeonXSize || yPos - i < 0 || xPos - j < 0 | cellMap[yPos + i * yDir, xPos + j * xDir] == 'X')
//                {
//                    msg += "Room does not fit\n";
//                    Debug.Log(msg);
//                    return false;
//                }
//            }
//        }
//        msg += "Room fits\n";
//        Debug.Log(msg);
//        return true;
//    }

//    private void FillCells(RoomObject room, int xStart, int yStart, RoomDirection rd)
//    {
//        switch (rd)
//        {
//            case RoomDirection.UpLeft:
//                for (int i = 0; i < room.ySize; i++)
//                {
//                    for (int j = 0; j < room.xSize; j++)
//                    {
//                        cellMap[yStart - i, xStart - j] = 'X';
//                    }
//                }
//                break;
//            case RoomDirection.DownLeft:
//                for (int i = 0; i < room.ySize; i++)
//                {
//                    for (int j = 0; j < room.xSize; j++)
//                    {
//                        cellMap[yStart + i, xStart - j] = 'X';
//                    }
//                }
//                break;
//            case RoomDirection.UpRight:
//                for (int i = 0; i < room.ySize; i++)
//                {
//                    for (int j = 0; j < room.xSize; j++)
//                    {
//                        cellMap[yStart - i, xStart + j] = 'X';
//                    }
//                }
//                break;
//            case RoomDirection.DownRight:
//                for (int i = 0; i < room.ySize; i++)
//                {
//                    for (int j = 0; j < room.xSize; j++)
//                    {
//                        cellMap[yStart + i, xStart + j] = 'X';
//                    }
//                }
//                break;
//        }
//    }
//}
