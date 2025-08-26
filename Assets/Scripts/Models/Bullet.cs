using UnityEngine;

public class Bullet : MonoBehaviour, IBullet, IPoolable
{
    [SerializeField] private int damage;
    [SerializeField] private float speed;
    [SerializeField] private float lifeTime;
    
    public int Damage => damage;
    public float Speed => speed;

    private Vector3 direction;
    private float currentLifeTime;

    private void Update()
    {
        if (currentLifeTime <= 0)
        {
            PoolManager.Instance.ReturnBulletToPool(this);
            return;
        }
        transform.Translate(direction * speed * Time.deltaTime);
        currentLifeTime -= Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        var health = other.GetComponent<Health>();
        if (health != null)
        {
            health.Damage(damage);
            PoolManager.Instance.ReturnBulletToPool(this);
        }
    }

    public void SetDirection(Vector3 direction)
    {
        this.direction = direction;
    }

    public void OnReturnToPool()
    {
        
    }

    public void OnGetFromPool()
    {
        currentLifeTime = lifeTime;
    }
}