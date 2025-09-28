using UnityEngine;

[DisallowMultipleComponent]
public class DoNotDestroy : MonoBehaviour
{
    public bool isPersistent;


    void Start()
    {
        if(isPersistent)
        {
            DontDestroyOnLoad(gameObject);
        }


    }

}
