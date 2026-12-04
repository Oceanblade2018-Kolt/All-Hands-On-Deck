using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{

    /*private Dictionary<EnemyType, ObjectPooler> _poolDictionary;


    private void Awake()
    {
        _poolDictionary = new Dictionary<EnemyType, ObjectPooler>()
        {
            { EnemyType.Orc, orcPool},
            { EnemyType.Dragon, dragonPool},
            { EnemyType.Kaiju, kaijuPool},
        };

        //if (Instance != null && Instance != this)
        //{
        //    Destroy(gameObject);
        //}
        //else
        //{
        //    Instance = this;
        //}
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }



    private void SpawnEnemy()
    {
        if (_poolDictionary.TryGetValue(CurrentWave.enemyType, out var pool))
        {
            GameObject spawnedObject = pool.GetPooledObject();
            spawnedObject.transform.position = transform.position;

            float healthMultiplier = 1f + (_waveCounter * 0.4f); // +40% per wave
            EnemyShip enemy = spawnedObject.GetComponent<EnemyShip>();
            enemy.Initialize(healthMultiplier);

            spawnedObject.SetActive(true);
        }
    }*/

}
