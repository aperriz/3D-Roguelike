using UnityEngine;
using System.Collections;

public class DoorController : MonoBehaviour
{
    public float openAngle = -100f;
    public float closeAngle = 0f;
    public float rotateSpeed = 30f;
    public bool opened = false;
    Collider[] colliders;

    private void Start()
    {
        colliders = GetComponents<Collider>();
    }

    public void OpenDoor()
    {
        if (gameObject.activeInHierarchy && !opened)
        {
            StartCoroutine(RotateDoor(openAngle));
            opened = true;
        }
        
    }

    public void CloseDoor()
    {
        if (gameObject.activeInHierarchy && opened)
        {
            opened = false;
            StartCoroutine(RotateDoor(closeAngle));
        }
    }

    private IEnumerator RotateDoor(float targetAngle)
    {
        float currentAngle = transform.localEulerAngles.y;
        float angleDifference = Mathf.DeltaAngle(currentAngle, targetAngle);
        float rotationSpeed = rotateSpeed * Time.deltaTime;

        while (Mathf.Abs(angleDifference) > 0.01f)
        {
            currentAngle = Mathf.MoveTowardsAngle(currentAngle, targetAngle, rotationSpeed);
            transform.localEulerAngles = new Vector3(0, currentAngle, 0);
            angleDifference = Mathf.DeltaAngle(currentAngle, targetAngle);
            yield return null;
        }

        foreach (Collider collider in colliders)
        {
            collider.enabled = !opened;
        }
    }
}
