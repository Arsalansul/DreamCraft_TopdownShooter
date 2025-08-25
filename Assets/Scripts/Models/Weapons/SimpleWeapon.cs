using UnityEngine;

public class SimpleWeapon : MonoBehaviour, IWeapon
{
    [SerializeField] private int bulletsCount;
    [SerializeField] private float fireRate;
    [SerializeField] protected Bullet bullet;
    [SerializeField] private Transform bulletDummy;
    
    public int BulletsCount => bulletsCount;
    public bool CanFire => fireRate > 0 && BulletsCount >= 0 && cd <=0;
    public float FireRate => fireRate;
    public IBullet Bullet => bullet;

    private float cd;

    void Update()
    {
        if (CanFire) return;
        
        cd -= Time.deltaTime;
    }

    public void Fire()
    {
        if (!CanFire) return;
        
        cd = 60 / fireRate;
        
        InstanceBullet();
    }

    protected virtual void InstanceBullet()
    {
        var bulletInstance = PoolManager.Instance.GetBulletFromPool();
        bulletInstance.transform.position = bulletDummy.position;
        bulletInstance.transform.rotation = Quaternion.identity;
        bulletInstance.SetDirection(bulletDummy.position - bulletDummy.parent.position);
    }
}