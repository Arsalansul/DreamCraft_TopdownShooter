using UnityEngine;

public interface IBullet
{
    int Damage { get; }
    float Speed { get; }
    void SetDirection(Vector3 direction);
}