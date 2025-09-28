using Mirror;
using System.Collections;
using UnityEngine;

public class LevelManager : NetworkBehaviour
{
    private void Start()
    {
        if (!isServer)
        {
            CmdDebugSpawnSword();
            return;
        }

        StartCoroutine(SpawnDelay());
    }

    [Command]
    private void CmdDebugSpawnSword()
    {
        StartCoroutine(SpawnDelay());
    }

    private IEnumerator SpawnDelay()
    {
        yield return new WaitForSeconds(1f);
        var loaded = Resources.Load<GameObject>("Weapons/Warrior/PP_Theme_01_Sword_Two-Handed_001");
        if (loaded != null)
        {
            GameObject sword = Instantiate(loaded);
            sword.transform.position = new Vector3(2, 1, 3);
            NetworkServer.Spawn(sword);
        }
    }

    public void PlayersReady()
    {
        RpcPlayersReady();

    }

    [ClientRpc]
    private void RpcPlayersReady()
    {

    }
}
