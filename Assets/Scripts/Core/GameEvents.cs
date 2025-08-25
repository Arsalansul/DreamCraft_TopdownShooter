using System;

public static class GameEvents
{
    public static event Action<IHealth> OnDeath;
    
    public static void InvokeOnDeath(IHealth target)
    {
        OnDeath?.Invoke(target);
    }
}