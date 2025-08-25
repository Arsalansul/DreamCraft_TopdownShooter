using System;

public interface IHealth
{
    int Count { get; }
    void Damage(int damage);
    event Action<IHealth> OnDeath;
}