using System.Collections.Generic;
using UnityEngine;

public class BurstWeapon : SimpleWeapon
{
    [SerializeField] private int burstBulletsCount;
    [SerializeField] private List<Transform> burstBulletsDummy;
    
    protected override void InstanceBullet()
    {
        for (int i = 0; i < burstBulletsDummy.Count; i++)
        {
            var bulletInstance = PoolManager.Instance.GetBulletFromPool();
            bulletInstance.transform.position = burstBulletsDummy[i].position;
            bulletInstance.transform.rotation = Quaternion.identity;
            bulletInstance.SetDirection(burstBulletsDummy[i].position - burstBulletsDummy[i].parent.position);
        }
    }
}