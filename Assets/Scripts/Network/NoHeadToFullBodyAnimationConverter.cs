using UnityEngine;
using Mirror;
using UnityEngine.Animations.Rigging;

public class NoHeadToFullBodyAnimationConverter : NetworkBehaviour
{
    [SerializeField] private GameObject headObject;
    [SerializeField] private GameObject aimObject;

    [SerializeField] private GameObject noBodyChestObject;
    [SerializeField] private GameObject fullBodyChestObject;

    public void Update()
    {
        SetHeadPosition(headObject.transform.position);
    }

    public void SetHeadPosition(Vector3 position)
    {
        if (!isLocalPlayer)
        {
            return;
        }

        if(!isServer)
        {
            CmdSetHeadPosition(position);
            return;
        }

        RpcSetHeadPosition(position);
    }


    [Command]
    private void CmdSetHeadPosition(Vector3 position)
    {
        RpcSetHeadPosition(position);
    }

    [ClientRpc]
    private void RpcSetHeadPosition(Vector3 position)
    {
        if (isLocalPlayer)
        {
            return;
        }

        aimObject.transform.position = position;
    }
}
