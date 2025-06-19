using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    [Header("Health Settings")]
    [SerializeField] private float _maxHealth = 100f;
    private float _currentHealth;

    public bool IsAlive { get; private set; } = true;

    private void Start()
    {
        _currentHealth = _maxHealth;
    }

    public void TakeDamage(float damage, Vector2 hitDirection, float force)
    {
        if (!IsAlive) return;

        _currentHealth -= damage;

        if (_currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        IsAlive = false;
        Destroy(gameObject); // Базовая смерть - просто удаляем объект
    }
}