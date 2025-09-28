using UnityEngine;

public class ImpactController : MonoBehaviour
{
    public void DestroyAfterTime(float time)
    {
        Destroy(gameObject, time);
    }
}
