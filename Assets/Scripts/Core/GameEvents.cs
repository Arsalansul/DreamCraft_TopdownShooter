using System;

public static class GameEvents
{
    public static event Action<PlayerController> OnPlayerDeath;
    public static event Action<Enemy> OnEnemyDeath;
    public static event Action<Enemy, PlayerController> OnEnemyDealDamage;
    public static event Action OnGameOver;
    
    public static void InvokeOnPlayerDeath(PlayerController player)
    {
        OnPlayerDeath?.Invoke(player);
    }
    
    public static void InvokeOnEnemyDeath(Enemy enemy)
    {
        OnEnemyDeath?.Invoke(enemy);
    }

    public static void InvokeOnEnemyDealDamage(Enemy enemy, PlayerController player)
    {
        OnEnemyDealDamage?.Invoke(enemy, player);
    }
    
    public static void InvokeOnGameOver()
    {
        OnGameOver?.Invoke();
    }
}