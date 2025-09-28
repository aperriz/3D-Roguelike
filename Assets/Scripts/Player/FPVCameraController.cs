using Mirror;
using UnityEngine;

public class FPVCamerController : MonoBehaviour
{
    private Camera cam;
    private Transform headTransform;

    [SerializeField] private GameObject head;
    [SerializeField] private float vOffset = 0.2345567f;
    [SerializeField] private float hOffset = 0.09814963f;

    private void Start()
    {
        cam = GetComponent<Camera>();
    }

    private void Update()
    {
        headTransform = head.transform;
    }

    void LateUpdate()
    {
        if (headTransform == null)
            return;
        Vector3 offset = headTransform.rotation * (Vector3.forward * hOffset + Vector3.up * vOffset);

        cam.transform.position = headTransform.position + offset;
    }
}
