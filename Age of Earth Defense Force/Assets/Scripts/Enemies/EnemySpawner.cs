using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public float SpawnTime;
    public float SpawnDelay = 2f;
    public int EnemiesToSpawn = 1;
    public GameObject EnemyPrefab;
    public EnemyHealth hp;
    public WaveManagement wm;
    public EnemyMovement em; 
    private void Start()
    {
        em = GetComponent<EnemyMovement>();
        wm = GameObject.Find("WaveManager").GetComponent<WaveManagement>();
    }
    void Update()
    {
        SpawnTime -= Time.deltaTime;
        int RandomizeEnemy = Random.Range(1, 3); //Generates 1 or 2 randomly
        if (SpawnTime <= 0 && EnemiesToSpawn >= 1 && RandomizeEnemy == 1)
        {
            EnemiesToSpawn -= 1;
            SpawnTime = SpawnDelay;
            NormalEnemySpawn();
        }
        
        else if (SpawnTime <= 0 && EnemiesToSpawn >= 1 && RandomizeEnemy == 2)
        {
            EnemiesToSpawn -= 1;
            SpawnTime = SpawnDelay;
            HealthyEnemySpawn();
        }
        else if(SpawnTime <= 0 && EnemiesToSpawn <= 0)
        {
            wm.Wave += 1;
            EnemiesToSpawn = 10 + wm.Wave;
            em.MovementSpeed += 0.1f;
        }
    }

    private void NormalEnemySpawn()
    {
        EnemyHealth spawnedenemy = Instantiate(EnemyPrefab).GetComponent<NormalEnemy>();
        spawnedenemy.transform.position = transform.position;

    }
    private void HealthyEnemySpawn()
    {
        EnemyHealth enemyspawned = Instantiate(EnemyPrefab).GetComponent<HealthyEnemy>();
        enemyspawned.transform.position = transform.position;
       
    }
}
