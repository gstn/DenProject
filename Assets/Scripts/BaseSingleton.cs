using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseSingleton<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T _instance;

    public static T Instance
    {
        get
        {
            if (_instance == null)
            {
                var aiManagerObject = new GameObject($"Singleton_{typeof(T)}");
                _instance = aiManagerObject.AddComponent<T>();
                _instance.BroadcastMessage("Init");
            }
            return _instance;
        }
    }

    public virtual void Init() { }
    // Start is called before the first frame update
    private void Awake()
    {
        if (BaseSingleton<T>.Instance != null && BaseSingleton<T>.Instance != this)
        {
            Destroy(this);
        }
        else
        {
            DontDestroyOnLoad(this);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
