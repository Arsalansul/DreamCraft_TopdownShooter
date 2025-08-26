using UnityEngine;

[RequireComponent(typeof(Health)), RequireComponent(typeof(MoveComponent)), RequireComponent(typeof(Rigidbody))]
public abstract class Enemy : MonoBehaviour, IPoolable
{
    [SerializeField] private int damage;
    [SerializeField] private float attackSpeed;
    [SerializeField] private MoveComponent moveComponent;
    [SerializeField] private Health health;
    
    private PlayerController target;
    
    public int Damage => damage;
    private float attackCooldown;
    
    void Update()
    {
        if (attackCooldown > 0)
        {
            attackCooldown -= Time.deltaTime;
            return;
        }
        
        if (!moveComponent.CanMove) return;
        FollowTarget();
    }

    public void SetTarget(PlayerController player)
    {
        target = player;
    }

    private void FollowTarget()
    {
        moveComponent.Move(target.transform.position - transform.position);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == target.gameObject)
        {
            DealDamage();
        }
    }

    private void DealDamage()
    {
        GameEvents.InvokeOnEnemyDealDamage(this, target);
        attackCooldown = 60 / attackSpeed;
    }

    public void OnReturnToPool()
    {
        moveComponent.SetCanMove(false);
        health.OnDeath -= OnDeath;
    }

    public void OnGetFromPool()
    {
        moveComponent.SetCanMove(true);
        health.Heal(health.Max);
        health.OnDeath += OnDeath;
    }

    private void OnDeath(IHealth health)
    {
        GameEvents.InvokeOnEnemyDeath(this);
    }
}