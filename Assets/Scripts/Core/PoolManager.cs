using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance { get; private set; }
    
    [Serializable]
    public class BulletsConfig
    {
        public Bullet prefab;
        public int initialSize = 100;
    }
    
    [Serializable]
    public class EnemyConfig
    {
        public Enemy prefab;
        public int initialSize = 100;
    }
    
    [SerializeField] private BulletsConfig bulletsConfig;
    [SerializeField] private List<EnemyConfig> enemyConfigs;
    
    private ObjectPool<Bullet> bulletsPool;
    private Dictionary<string, ObjectPool<Enemy>> enemyPools = new();
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            InitializePools();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void InitializePools()
    {
        var bulletsPoolParent = new GameObject(bulletsConfig.prefab.name + "Pool");
        bulletsPoolParent.transform.SetParent(transform);
        bulletsPool = new ObjectPool<Bullet>(bulletsConfig.prefab, bulletsPoolParent.transform, bulletsConfig.initialSize);

        var enemiesParent = new GameObject("Enemies");
        enemiesParent.transform.SetParent(transform);
        foreach (var enemyConfig in enemyConfigs)
        {
            var enemyPoolParent = new GameObject(enemyConfig.prefab.name + "Pool");
            enemyPoolParent.transform.SetParent(enemiesParent.transform);
            enemyPools.Add(enemyConfig.prefab.name, new ObjectPool<Enemy>(enemyConfig.prefab, enemyPoolParent.transform, enemyConfig.initialSize));
        }
    }

    public Bullet GetBulletFromPool()
    {
        return bulletsPool.Get();
    }
    
    public void ReturnBulletToPool(Bullet bullet)
    {
        bulletsPool.Return(bullet);
    }
    
    public Enemy GetEnemyFromPool(Enemy enemy)
    {
        return enemyPools[enemy.name].Get();
    }
    
    public void ReturnEnemyToPool(Enemy enemy)
    {
        enemyPools[enemy.name].Return(enemy);
    }
} 