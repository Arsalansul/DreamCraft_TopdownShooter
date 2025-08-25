using UnityEngine;
using System.Collections.Generic;

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance { get; private set; }
    
    [System.Serializable]
    public class BulletsConfig
    {
        public Bullet prefab;
        public int initialSize = 100;
    }
    
    [SerializeField] private BulletsConfig bulletsConfig;
    
    private ObjectPool<Bullet> bulletsPool;
    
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
    }

    public Bullet GetBulletFromPool()
    {
        return bulletsPool.Get();
    }
    
    public void ReturnGBulletToPool(Bullet bullet)
    {
        bulletsPool.Return(bullet);
    }
} 