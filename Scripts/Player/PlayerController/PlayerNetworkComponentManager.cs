using Mirror;
using UnityEngine;

public class PlayerNetworkComponentManager : NetworkBehaviour
{
    [SerializeField] private Behaviour[] scriptsToDisable;

    void Start()
    {
        if(!isLocalPlayer)
        {
            foreach (Behaviour b in scriptsToDisable)
            {
                if(b.GetType() == typeof(Camera))
                {
                    Destroy(b.gameObject);
                }
                else
                {
                    Destroy(b);
                }
            }
        }
    }
}
