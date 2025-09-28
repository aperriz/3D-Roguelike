using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class RoomBehaviour : MonoBehaviour
{
    [System.Serializable]
    public class RoomElement
    {
        public GameObject wall;
        public GameObject door;
    }

    public List<RoomElement> elements = new List<RoomElement>();

    public void UpdateRoom(bool[] status)
    {
        if (status.Length != elements.Count)
        {
            Debug.LogError("Status array length doesn't match the number of elements!");
            return;
        }

        for (int i = 0; i < elements.Count; i++)
        {
            elements[i].door.SetActive(status[i]);
            elements[i].wall.SetActive(!status[i]);
        }
    }
}




/*
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomBehaviour : MonoBehaviour
{
    public GameObject[] walls; // 0 - Up 1 -Down 2 - Right 3- Left
    public GameObject[] doors;

    public void UpdateRoom(bool[] status)
    {
        for (int i = 0; i < status.Length; i++)
        {
            doors[i].SetActive(status[i]);
            walls[i].SetActive(!status[i]);
        }
    }
}
*/