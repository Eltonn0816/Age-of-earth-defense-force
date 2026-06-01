using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public float SpawnTime;
    public float SpawnDelay = 2f;
    public int EnemiesToSpawn = 1;
    public GameObject EnemyPrefab;
    // Update is called once per frame
    void Update()
    {
        SpawnTime -= Time.deltaTime;
        if (SpawnTime <= 0 && EnemiesToSpawn >= 1)
        {
            EnemiesToSpawn -= 1;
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
