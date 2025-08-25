using UnityEngine;

public class Bullet : MonoBehaviour, IBullet
{
    [SerializeField] private int damage;
    [SerializeField] private float speed;
    [SerializeField] private float lifeTime;
    
    public int Damage => damage;
    public float Speed => speed;

    private Vector3 direction;

    private void Update()
    {
        if (lifeTime <= 0)
        {
            PoolManager.Instance.ReturnGBulletToPool(this);
            return;
        }
        transform.Translate(direction * speed * Time.deltaTime);
        lifeTime -= Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        var health = other.GetComponent<Health>();
        if (health != null)
        {
            health.Damage(damage);
        }
    }

    public void SetDirection(Vector3 direction)
    {
        this.direction = direction;
    }
}