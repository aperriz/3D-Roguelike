using UnityEngine;

public class ChestLidAnimController : MonoBehaviour
{
    [SerializeField] private ChestController cc;

    private void Start()
    {
        if (cc == null)
        {
            cc = GetComponentInParent<ChestController>();
        }
    }

    public void LidOpen()
    {
        cc.SpawnLoot();
    }

}
