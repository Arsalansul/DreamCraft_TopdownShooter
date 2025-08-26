using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private EnemyManager enemyManager;
    
    void Start()
    {
        GameEvents.OnEnemyDealDamage += OnEnemyDealDamage;
        GameEvents.OnPlayerDeath += OnPlayerDeath;

        enemyManager.StartSpawn();
    }

    private void OnEnemyDealDamage(Enemy enemy, PlayerController player)
    {
        player.TakeDamage(enemy.Damage);
    }

    private void OnPlayerDeath(PlayerController player)
    {
        GameEvents.InvokeOnGameOver();
        enemyManager.StopSpawn();
    }

    void OnDestroy()
    {
        GameEvents.OnEnemyDealDamage -= OnEnemyDealDamage;
        GameEvents.OnPlayerDeath -= OnPlayerDeath;
    }
}