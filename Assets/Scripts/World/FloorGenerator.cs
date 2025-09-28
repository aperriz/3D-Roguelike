using UnityEngine;

public class FloorGenerator : MonoBehaviour
{
    [Header("Floor Size")]
    public int xPosFloors = 0;
    public int xNegFloors = 0;
    public int zPosFloors = 0;
    public int zNegFloors = 0;

    [Header("Floor Prefab")]
    public GameObject floorPrefab;

    
    public void GenerateFloor()
    {
        // Destroy all the floors
        DestroyAllFloors();

        // Generate the floors
        GenerateFloors();
    }

    // Function to generate the floors
    private void GenerateFloors()
    {
        int floorCount = 0;

        for (int i = 0; i < xPosFloors; i++)
        {
            for (int j = 0; j < zPosFloors; j++)
            {
                GameObject floor = Instantiate(floorPrefab, new Vector3(i * 8, transform.position.y, j * 8), Quaternion.identity, transform);
                floor.transform.eulerAngles = new Vector3(0, 0, 90);
                floorCount++;
            }

            for (int j = 0; j < zNegFloors; j++)
            {
                GameObject floor = Instantiate(floorPrefab, new Vector3(i * 8, transform.position.y, -j * 8), Quaternion.identity, transform);
                floor.transform.eulerAngles = new Vector3(0, 0, 90);
                floorCount++;
            }
        }

        for (int i = 0; i < xNegFloors; i++)
        {
            for (int j = 0; j < zPosFloors; j++)
            {
                GameObject floor = Instantiate(floorPrefab, new Vector3(-i * 8, transform.position.y, j * 8), Quaternion.identity, transform);
                floor.transform.eulerAngles = new Vector3(0, 0, 90);
                floorCount++;
            }

            for (int j = 0; j < zNegFloors; j++)
            {
                GameObject floor = Instantiate(floorPrefab, new Vector3(-i * 8, transform.position.y, -j * 8), Quaternion.identity, transform);
                floor.transform.eulerAngles = new Vector3(0, 0, 90);
                floorCount++;
            }
        }

            Debug.Log("Total Floors: " + floorCount);
    }

    // Function to destroy all the floors
    public void DestroyAllFloors()
    {
        // Get children of the floor generator

        Transform[] children = new Transform[transform.childCount];

        for (int i = 0; i < transform.childCount; i++)
        {
            children[i] = transform.GetChild(i);
        }

        // Destroy all the children

        foreach (Transform child in children)
        {
            DestroyImmediate(child.gameObject);
        }
    }

}
