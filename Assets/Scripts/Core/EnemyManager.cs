using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [SerializeField] private float spawnCooldown;
    [SerializeField] private List<Enemy> enemies;
    [SerializeField] private PlayerController player;

    private float cd;
    private bool canSpawn;

    void Update()
    {
        if (!canSpawn) return;
        
        cd -= Time.deltaTime;
        if (cd <= 0)
        {
            var randomPos = RandomPosition();
            randomPos.y = 1;
            SpawnEnemy(randomPos);
            cd = spawnCooldown;
        }
    }

    public void StartSpawn()
    {
        canSpawn = true;
        cd = 0;
    }

    public void StopSpawn()
    {
        canSpawn = false;
    }
    
    private void SpawnEnemy(Vector3 position)
    {
        var enemy = PoolManager.Instance.GetEnemyFromPool(enemies[Random.Range(0, enemies.Count)]);
        enemy.transform.position = position;
        enemy.SetTarget(player);
    }

    private Vector3 RandomPosition()
    {
        var side = Random.Range(0, 4);
        var viewportPosition = Vector3.zero;
        switch (side)
        {
            case 0:
                viewportPosition = new Vector3(-0.1f, Random.value, 10.0f);
                break;
            case 1:
                viewportPosition = new Vector3(Random.value, -0.1f, 10.0f);
                break;
            case 2:
                viewportPosition = new Vector3(1.1f, Random.value, 10.0f);
                break;
            case 3:
                viewportPosition = new Vector3(Random.value, 1.1f, 10.0f);
                break;
                
        }
        return Camera.main.ViewportToWorldPoint(viewportPosition);
    }
}