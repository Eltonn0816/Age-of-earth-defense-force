using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public float SpawnTime;
    public float SpawnDelay = 2f;
    public GameObject EnemyPrefab;
    // Update is called once per frame
    void Update()
    {
        SpawnTime -= Time.deltaTime;
        if(SpawnTime <= 0)
        {
            SpawnTime = SpawnDelay;
            EnemySpawn();
        }
    }

    private void EnemySpawn()
    {
        GameObject spawnedenemy = GameObject.Instantiate(EnemyPrefab);
        spawnedenemy.transform.position = transform.position; 
    }
}
