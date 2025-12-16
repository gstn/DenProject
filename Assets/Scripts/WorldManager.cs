using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldManager : MonoBehaviour
{

    private static WorldManager _instance;

    public List<EnemyScript> AIs = new List<EnemyScript>();
    public Transform playerTransform; //player
    public GameObject playerPrefab;
    public GameObject playerGO;

    public static WorldManager Instance
    {
        get
        {
            if (_instance == null)
            {
                var aiManagerObject = new GameObject("_WorldManager");
                _instance = aiManagerObject.AddComponent<WorldManager>();
            }

            return _instance;
        }
    }



    void Awake()
    {
        if(_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
        }
    }

    private void Start()
    {
        
    }

    public void RegisterPlayer(GameObject _player)
    {
        playerGO = _player;
    }

    public void UnregisterAI(GameObject _player)
    {
        playerGO = null;
    }
}
