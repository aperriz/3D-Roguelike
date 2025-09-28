using Mirror;
using UnityEngine;

public class TargetFollowCamera : NetworkBehaviour
{
    public Transform cameraTransform;
    public float followSpeed = 10f;
    public float defaultDistance = 100f;
    public float maxDistance = 1000f;

    int layerMask;

    private void Start()
    {
        // Everything except the player
        layerMask = ~LayerMask.GetMask("Player", "Weapon", "Ability", "Aim Ignore");
    }

    void LateUpdate()
    {
        if (!isLocalPlayer)
        {
            return;
        }

        RaycastHit hit;

        if (Physics.Raycast(cameraTransform.position, cameraTransform.forward, out hit, maxDistance, layerMask) && !hit.transform.IsChildOf(cameraTransform.parent)
            && !hit.collider.gameObject.CompareTag("CameraIgnore"))
        {
            Vector3 newPos = Vector3.Lerp(transform.position, hit.point, followSpeed * Time.deltaTime);
            if (!isServer)
            {
                CmdUpdateCameraPosition(newPos);
            }
            else
            {
                transform.position = newPos;
            }

        }
        else
        {
            Vector3 newPos = Vector3.Lerp(transform.position, cameraTransform.position + cameraTransform.forward * defaultDistance, followSpeed * Time.deltaTime);

            if(!isServer)
            {
                CmdUpdateCameraPosition(newPos);
            }
            else
            {
                transform.position = newPos;
            }
            
        }
    }

    [Command(requiresAuthority = false)]
    private void CmdUpdateCameraPosition(Vector3 newPosition)
    {
        transform.position = newPosition;
    }
}