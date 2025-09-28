using Mirror;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : NetworkBehaviour
{
    [SyncVar(hook = nameof(OnLevelChange))][ReadOnly] public int level = 0;
    List<CCSpawn> ccSpawns = new();
    [SerializeField] private GameObject portalPrefab;

    private float timer = 0;

    private bool foundSpawns = false;
    public bool setFirstLevel = false;
    [SyncVar] public int spawnIndex = 0;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {

        var netIdentity = GetComponent<NetworkIdentity>();
        if (netIdentity != null)
        {
            Debug.Log($"[DebugSceneId] {gameObject.name} SceneId={netIdentity.sceneId} NetId={netIdentity.netId}");
        }
    }

    private void LateUpdate()
    {
        if(SceneManager.GetActiveScene().name == "Main Menu")
        {
            Destroy(gameObject);
        }

        if (foundSpawns && timer < 5)
            return;

        timer += Time.deltaTime;

        ccSpawns = FindObjectsByType<CCSpawn>(FindObjectsSortMode.InstanceID).ToList();

        if (ccSpawns.Count == 0)
        {
            //Debug.LogError("No CCSpawns found in the scene.");
            return;
        }

        foundSpawns = true;

        if (ccSpawns.Count > NetworkServer.maxConnections)
        {
            for (int i = NetworkServer.maxConnections; i < ccSpawns.Count; i++)
            {
                ccSpawns.RemoveAt(NetworkServer.maxConnections);
            }
        }


    }

    private void Update()
    {
        if (isServer && GameManager.instance != null && !setFirstLevel)
        {
            level = 1;
            setFirstLevel = true;
        }
    }

    public void PlayersReady()
    {

    }

    public async Task<Transform> GetCCSpawn()
    {
        await WaitUntil(() => ccSpawns.Count > spawnIndex, 15f);

        CCSpawn selected = ccSpawns.ElementAt(spawnIndex);

        if (!isServer)
        {
            CmdIncrementSpawn();
        }
        else
        {
            spawnIndex++;
        }

        if (selected == null)
        {
            Debug.LogError("No CCSpawns available.");
            return null;
        }

        Transform t = selected.gameObject.transform;

        return t;
    }

    private void OnLevelChange(int oldValue, int newValue)
    {
        if (GameManager.instance == null)
            return;

        GameManager.instance.level = newValue;
        for (int i = NetworkedGameManager.instance.GetDeadPlayers().Count - 1; i >= 0; i--)
        {
            PlayerEntity player = NetworkServer.spawned[NetworkedGameManager.instance.GetDeadPlayers()[i]].GetComponent<PlayerEntity>();
            if (player != null)
            {
                player.Revive();
            }
        }
    }

    async Task WaitUntil(System.Func<bool> condition, float timeout)
    {
        float time = 0;
        while (!condition() && time < timeout)
        {
            time += Time.deltaTime;
            await Task.Yield(); // or Task.Delay(ms) if you want to throttle
        }
    }

    public void SpawnPortal(RoomBehaviour room)
    {
        if (!isServer)
            return;

        GameObject portal = Instantiate(portalPrefab, room.transform.position, Quaternion.identity);
        NetworkServer.Spawn(portal);
    }

    public void SpawnOnServer(GameObject obj)
    {
        if (!isServer)
        {
            CmdSpawnOnServer(obj);
            return;
        }

        NetworkServer.Spawn(obj);
    }

    [Command(requiresAuthority = false)]
    public void CmdSpawnOnServer(GameObject obj)
    {
        NetworkServer.Spawn(obj);
    }

    [Command(requiresAuthority = false)]
    private void CmdIncrementSpawn()
    {
        spawnIndex++;
    }
}
