using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;

public class DungeonCreate : MonoBehaviour
{
    public int totalRooms = 8; // 想要生成的总房间数
    public int gridSize = 10; // 布局网格的大小 (10x10)
    public List<GameObject> roomPrefab; 
    public float roomSpacing = 20f;
    private int[,] floorPlan; // 用二维数组记录哪个网格有房间。0代表空，1代表有房间。
    private List<Vector2Int> roomPositions = new List<Vector2Int>(); // 记录所有房间的网格坐标
    private Queue<Vector2Int> roomsToCreate = new Queue<Vector2Int>(); // 等待处理（创建邻居）的房间队列
    public Vector3 Playerpos=new Vector3(0,0,0);
    public GameObject player;
    public NavMeshSurface nms;

    void Start()
    {
        nms=GetComponent<NavMeshSurface>();
        GenerateDungeonLayout();
        InstantiateRooms();
        nms.BuildNavMesh();
    }

    void GenerateDungeonLayout()
    {
        floorPlan = new int[gridSize, gridSize];
        // 从网格的中心开始创建第一个房间
        Vector2Int startPos = new Vector2Int(gridSize / 2, gridSize / 2);
        floorPlan[startPos.x, startPos.y] = 1;
        roomPositions.Add(startPos);
        roomsToCreate.Enqueue(startPos);

        int createdRoomCount = 1;

        // 当还有房间需要处理，并且还没生成够总数时
        while (roomsToCreate.Count > 0 && createdRoomCount < totalRooms)
        {
            Vector2Int currentRoomPos = roomsToCreate.Dequeue();

            // 检查当前房间的上下左右四个方向
            List<Vector2Int> possibleDirections = new List<Vector2Int>
            {
                new Vector2Int(0, 1),  // 上 (North)
                new Vector2Int(1, 0),  // 右 (East)
                new Vector2Int(0, -1), // 下 (South)
                new Vector2Int(-1, 0) // 左 (West)
            };

            // 随机打乱方向顺序，让扩展更随机
            ShuffleList(possibleDirections);

            foreach (Vector2Int dir in possibleDirections)
            {
                if (createdRoomCount >= totalRooms) break;

                Vector2Int newPos = currentRoomPos + dir;

                // 检查新位置是否在网格内且没有被占用
                if (newPos.x >= 0 && newPos.x < gridSize && newPos.y >= 0 && newPos.y < gridSize && floorPlan[newPos.x, newPos.y] == 0)
                {
                    // 简单的检查：确保新房间旁边只有当前房间这一个邻居（避免房间挤在一起形成环状）
                    if (CountNeighbors(newPos) <= 1)
                    {
                        // 有一定的概率（比如70%）在这个位置创建房间，增加随机性
                        if (Random.Range(0f, 1f) < 0.7f)
                        {
                            floorPlan[newPos.x, newPos.y] = 1;
                            roomPositions.Add(newPos);
                            roomsToCreate.Enqueue(newPos);
                            createdRoomCount++;
                        }
                    }
                }
            }
        }
        Debug.Log("地牢布局生成完成！共有房间: " + createdRoomCount);
    }

    // 计算一个网格位置周围有多少个房间
    int CountNeighbors(Vector2Int pos)
    {
        int count = 0;
        if (pos.x > 0) count += floorPlan[pos.x - 1, pos.y]; // 左
        if (pos.x < gridSize - 1) count += floorPlan[pos.x + 1, pos.y]; // 右
        if (pos.y > 0) count += floorPlan[pos.x, pos.y - 1]; // 下
        if (pos.y < gridSize - 1) count += floorPlan[pos.x, pos.y + 1]; // 上
        return count;
    }

    // 辅助函数：随机打乱一个列表
    void ShuffleList<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            T temp = list[i];
            int randomIndex = Random.Range(i, list.Count);
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    void InstantiateRooms()
    {
        int i = -1;
        
        if (roomPrefab == null)
        {
            Debug.LogError("Room Prefab 没有赋值！");
            return;
        }
        foreach (Vector2Int pos in roomPositions)
        {
            i++;
            // 计算房间在世界中的实际位置
            Vector3 worldPos = new Vector3(pos.x * roomSpacing, 0, pos.y * roomSpacing);
            if (i == 0) //创建初始房间
            { 
            GameObject newRoom = Instantiate(roomPrefab[0], worldPos, Quaternion.identity, this.transform);
            newRoom.name = "Room_" + pos.x + "_" + pos.y;
            Playerpos=newRoom.transform.position+new Vector3(0,3,0);
            ConfigureRoomDoors(newRoom, pos);
            }
            else if(i==roomPositions.Count-1)
            {
                GameObject newRoom = Instantiate(roomPrefab[3], worldPos, Quaternion.identity, this.transform);
                ConfigureRoomDoors(newRoom, pos);
            }
            else
            {
                int k = Random.Range(1, roomPrefab.Count-1);
                GameObject newRoom = Instantiate(roomPrefab[k], worldPos, Quaternion.identity, this.transform);
                ConfigureRoomDoors(newRoom, pos);

            }
        }
        GameObject Player = Instantiate(player, Playerpos, Quaternion.identity, this.transform);
    }

    void ConfigureRoomDoors(GameObject room, Vector2Int gridPos)
    {
        // 获取房间的RoomData组件，我们需要先创建这个组件
        RoomData roomData = room.GetComponent<RoomData>();
        if (roomData == null) roomData = room.AddComponent<RoomData>();

        // 检查上下左右四个方向是否有邻居房间
        bool hasNorthNeighbor = (gridPos.y < gridSize - 1) && floorPlan[gridPos.x, gridPos.y + 1] == 1;
        bool hasEastNeighbor = (gridPos.x < gridSize - 1) && floorPlan[gridPos.x + 1, gridPos.y] == 1;
        bool hasSouthNeighbor = (gridPos.y > 0) && floorPlan[gridPos.x, gridPos.y - 1] == 1;
        bool hasWestNeighbor = (gridPos.x > 0) && floorPlan[gridPos.x - 1, gridPos.y] == 1;

        // 设置门的状态（有邻居就开门，否则关门/是墙）
        roomData.hasNorthDoor = hasNorthNeighbor;
        roomData.hasEastDoor = hasEastNeighbor;
        roomData.hasSouthDoor = hasSouthNeighbor;
        roomData.hasWestDoor = hasWestNeighbor;
        Transform doorNorth = room.transform.Find("North");
        if (doorNorth != null)
        {
            Transform wall = doorNorth.Find("Wall");
            if (wall != null) wall.gameObject.SetActive(!hasNorthNeighbor);
        }
        Transform doorSouth = room.transform.Find("South");
        if (doorSouth != null)
        {
            Transform wall = doorSouth.Find("Wall");
            if (wall != null) wall.gameObject.SetActive(!hasSouthNeighbor);
        }
        Transform doorEast = room.transform.Find("East");
        if (doorEast != null)
        {
            Transform wall = doorEast.Find("Wall");
            if (wall != null) wall.gameObject.SetActive(!hasEastNeighbor);
        }
        Transform doorWest = room.transform.Find("West");
        if (doorWest != null)
        {
            Transform wall = doorWest.Find("Wall");
            if (wall != null) wall.gameObject.SetActive(!hasWestNeighbor);
        }
    }
}