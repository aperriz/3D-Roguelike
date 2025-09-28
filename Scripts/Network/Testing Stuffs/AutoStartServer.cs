using UnityEngine;
using Mirror;

public class AutoStartServer : NetworkBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        NetworkManager.singleton.StartHost();
    }
}
