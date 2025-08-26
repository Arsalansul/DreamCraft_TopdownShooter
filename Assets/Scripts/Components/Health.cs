using System;
using UnityEngine;

public class Health : MonoBehaviour, IHealth
{
    [SerializeField] private int maxHealth = 100;
    
    public int Max => maxHealth;
    public int Current => currentHealth;
    private int currentHealth;

    public event Action<IHealth> OnDeath;
    
    public void Damage(int damage)
    {
        currentHealth -= damage;
        
        Debug.Log("Damage " + name);
        if (Current <= 0)
        {
            OnDeath?.Invoke(this);
            Debug.Log("Deth " + name);
        }
    }

    public void Heal(int heal)
    {
        var total = currentHealth + heal;
        currentHealth = total > maxHealth ? maxHealth : total;
    }
}