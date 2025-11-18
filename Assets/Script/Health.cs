using UnityEngine;
using System;

public class Health : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth { get; private set; }

    public event Action<GameObject> OnDeath;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount, GameObject attacker = null)
    {
        if (amount <= 0) return;
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            Die(attacker);
        }
    }

    void Die(GameObject attacker)
    {
        // Bisa ganti efek, animasi, spawn wreck, dll.
        OnDeath?.Invoke(attacker);
        Destroy(gameObject);
    }
}
