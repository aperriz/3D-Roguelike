using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

[CreateAssetMenu(fileName = "Room", menuName = "Scriptable Objects/Room")]
public class RoomObject : ScriptableObject
{
    public enum SpawnFloorsEnum
    {
        Floor1,
        Floor2,
        Floor3,
        Floor4,
        Floor5,
        Floor6,
        Floor7,
        Floor8,
        Floor9,
        Floor10
    }

    [Header("Room Information")]
    public float xSize;
    public float ySize;
    public Vector2Int minPosition;
    public Vector2Int maxPosition;
    public bool obligatory;
    public GameObject roomPrefab;

    [Header("Room Settings")]
    public float maxEnemyWeight = 1f;
    public float maxItemWeight = 1f;
    public float roomWeight = 1f;
}