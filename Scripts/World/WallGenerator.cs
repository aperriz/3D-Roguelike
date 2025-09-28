using UnityEngine;

public class WallGenerator : MonoBehaviour
{

    

    [Header("Straight Wall Size")]

    [Tooltip("Number of walls on the positive x axis")]
    [SerializeField] private int xPosWalls = 0;

    [Tooltip("Number of walls on the negative x axis")]
    [SerializeField] private int xNegWalls = 0;

    [Tooltip("Number of walls on the positive z axis")]
    [SerializeField] private int zPosWalls = 0;

    [Tooltip("Number of walls on the negative z axis")]
    [SerializeField] private int zNegWalls = 0;

    [Tooltip("Wall height")]
    [SerializeField] private float wallHeight = 1;

    [Header("Wall Prefab")]

    [Tooltip("The wall prefab to be used")]
    [SerializeField] private GameObject wallPrefab;

    public void GenerateWall()
    {
        // Destroy all the walls
        DestroyAllWalls();

        GenerateWalls();
    }

    // Function to generate the walls
    private void GenerateWalls()
    {
        int wallCount = 0;

        for(int k = 0; k < wallHeight; k++){

            if (xPosWalls > 0)
            {
                for (int i = 0; i < xPosWalls; i++)
                {
                    Instantiate(wallPrefab, new Vector3(i * 8, k * 8, 0) + transform.position, Quaternion.identity, transform); wallCount++;
                    wallCount++;
                }
            }

            if (zPosWalls > 0)
            {
                for (int i = 0; i < zPosWalls; i++)
                {
                    Instantiate(wallPrefab, new Vector3(0, k * 8, i * 8) + transform.position, Quaternion.identity, transform);
                    wallCount++;

                }
            }

            if (xNegWalls > 0)
            {
                for (int i = 0; i < xNegWalls; i++)
                {
                    GameObject wall = Instantiate(wallPrefab, new Vector3(-i * 8, k * 8, 0) + transform.position, Quaternion.identity, transform);
                    wall.transform.eulerAngles = new Vector3(0, 270, 0);
                    wallCount++;
                }
            }

            if (zNegWalls > 0)
            {
                for (int i = 0; i < zNegWalls; i++)
                {
                    GameObject wall = Instantiate(wallPrefab, new Vector3(0, k * 8, -i * 8) + transform.position, Quaternion.identity, transform);
                    wall.transform.eulerAngles = new Vector3(0, 270, 0);
                    wallCount++;
                }
            }
        }

        Debug.Log("Total Walls: " + wallCount);
    }

    // Function to destroy all the walls
    public void DestroyAllWalls()
    {
        // Get children of the wall generator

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


/*
    public enum CurvedWallType
    {
        Left,
        Right
    }

    [Header("Curved Wall Settings")]

    [Tooltip("Curves walls based on parameters")]
    [SerializeField] private bool curved = false;

    [Tooltip("The number of segments in the wall")]
    [SerializeField] private int curveSegments = 10;

    [Tooltip("The total angle of the wall")]
    [SerializeField] private float curveAngle = 90;

    [Tooltip("The type of curved wall")]
    [SerializeField] private CurvedWallType curvedWallType = CurvedWallType.Left;
 
    if(curved)
        {
            GenerateCurvedWalls();
        }
        else
        {
            GenerateWalls();
        }


    void GenerateCurvedWalls()
    {
        if (wallPrefab == null)
        {
            Debug.LogError("Wall Prefab is not assigned!");
            return;
        }

        float angleStep = curveAngle / curveSegments; // Angle between each segment
        float angleStepRad = Mathf.Deg2Rad * angleStep; // Convert to radians

        // Calculate radius using chord length formula
        float radius = 4 / Mathf.Tan(angleStepRad / 2);

        for (int i = 0; i < curveSegments; i++)
        {
            // Compute angle for this segment
            float angle = -curveAngle / 2 + i * angleStep;
            float radAngle = Mathf.Deg2Rad * angle;

            float x = radius * Mathf.Sin(radAngle);
            float z = radius * Mathf.Cos(radAngle);

            // Instantiate the segment at the calculated position
            GameObject segment = Instantiate(wallPrefab, transform);
            segment.transform.position = new Vector3(x, 0, z);

            // Rotate the segment to align with the arc
            segment.transform.rotation = Quaternion.Euler(0, angle - 270, 0);

            // Adjust scale to match segment width (if needed)
            Vector3 scale = segment.transform.localScale;
            
            segment.transform.localScale = scale;
        }
    }
  
  
 
 */