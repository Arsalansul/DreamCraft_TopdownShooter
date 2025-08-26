using System;

public interface IHealth
{
    int Current { get; }
    int Max { get; }
    void Damage(int damage);
    event Action<IHealth> OnDeath;
}