using System;
using UnityEngine;

public class Health : MonoBehaviour, IHealth
{
    [SerializeField] private int count = 100;
    public int Count => count;

    public event Action<IHealth> OnDeath;
    
    public void Damage(int damage)
    {
        count -= damage;
        if (count <= 0)
        {
            // GameEvents.InvokeOnDeath(this);
            OnDeath?.Invoke(this);
        }
    }
}