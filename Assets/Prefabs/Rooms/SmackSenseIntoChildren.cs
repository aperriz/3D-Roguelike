using UnityEngine;

public class SmackSenseIntoChildren : MonoBehaviour
{
    public float xAdjust, yAdjust, zAdjust;

    public void SmackSenseIntoChildrenFunc()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).position = new Vector3(transform.GetChild(i).position.x + xAdjust, transform.GetChild(i).position.y + yAdjust, transform.GetChild(i).position.z + zAdjust);
        }
    }
}
