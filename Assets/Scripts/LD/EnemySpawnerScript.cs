using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SpawnMethod { Start, OnEvent};

[System.Serializable]
public struct EnemySpawnConfig
{
    public EnemyConfig enemyConfig;
    [Range(0.0f, 1.0f)]
    public float spawnWeight;

    public bool IsValid() { return enemyConfig != null && enemyConfig.spawnedPrefab != null; }
}
public class EnemySpawnerScript : MonoBehaviour
{

    public List<EnemySpawnConfig> enemySpawnConfigs;
    public SpawnMethod spawnMethod = SpawnMethod.Start;
    private EnemyScript spawnedEnemyScript = null;
    // Start is called before the first frame update
    void Start()
    {
        enabled = false;
        if(spawnMethod == SpawnMethod.Start)
        {
            Spawn();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Spawn()
    {
        float totalSpawnWeight = .0f;
        float[] enemySpawnRanges = new float[enemySpawnConfigs.Count];
        List<float> enemySpawnLadder = new List<float>();
        //ex first enemy weight -> 0.8
        // second enemy weight -> 0.6
        //
        for (int i = 0; i < enemySpawnConfigs.Count; i++)
        {
            if (enemySpawnConfigs[i].IsValid())
            {
                if (enemySpawnConfigs[i].spawnWeight < 0)
                {
                    Debug.LogError(this.gameObject + " spawn weight is negative! FIX ME !");
                }
                totalSpawnWeight += enemySpawnConfigs[i].spawnWeight;
                enemySpawnRanges[i] = totalSpawnWeight;
                enemySpawnLadder.Add(totalSpawnWeight);
            }
        }

        if (enemySpawnLadder.Count != 0)
        {
            //then  enemySpawnRanges is [0] -> 0.8 ; [1] -> 1.4
            float draw = Random.Range(0, totalSpawnWeight);
            //draw a number between
            int spawnIndex = 0;
            while (spawnIndex < enemySpawnLadder.Count && draw >= enemySpawnLadder[spawnIndex])
            {
                spawnIndex++;
            }

            EnemySpawnConfig wantedEnemyConfig = enemySpawnConfigs[spawnIndex];

            spawnedEnemyScript = GameObject.Instantiate<EnemyScript>(wantedEnemyConfig.enemyConfig.spawnedPrefab, this.transform.position, this.transform.rotation);
            spawnedEnemyScript.EnemyConfig = wantedEnemyConfig.enemyConfig;
            
            spawnedEnemyScript.gameObject.name += gameObject.name; 
        }
    }
    private void OnValidate()
    {
        for (int i = 0; i < enemySpawnConfigs.Count; i++)
        {
            if (enemySpawnConfigs[i].enemyConfig != null)
            {
                if (enemySpawnConfigs[i].enemyConfig.spawnedPrefab == null)
                {
                    Debug.LogError("Missing prefab to instantiate in EnemyConfig -> " + enemySpawnConfigs[i].enemyConfig.name, enemySpawnConfigs[i].enemyConfig);
                }
            }
            else
            {
                Debug.LogWarning("Missing EnemyConfig in enemySpawnConfigs list at index["+i+"], may cause unwanted behavior, CLEAN ME !!!", this);
            }
        }
    }
}
