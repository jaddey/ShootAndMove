using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public interface IDamageable
{
    void TakeDamage(float damage, Vector2 hitDirection, float force);
    bool IsAlive { get; }
}



public class PlayerHealth : MonoBehaviour, IDamageable
{
    [Header("Настройки")]
    [SerializeField] private float _maxHealth = 100f;
    [SerializeField] private float _invincibilityTime = 0.5f;

    [Header("Эффекты")]
    [SerializeField] private ParticleSystem _hitEffect;
    [SerializeField] private AudioClip _hitSound;

    private float _currentHealth;
    private float _lastDamageTime;
    private Rigidbody2D _rb;

    public bool IsAlive { get; private set; } = true;

    void Start()
    {
        _currentHealth = _maxHealth;
        _rb = GetComponent<Rigidbody2D>();
    }

    public void TakeDamage(float damage, Vector2 hitDirection, float force)
    {
        if (!IsAlive || Time.time < _lastDamageTime + _invincibilityTime)
            return;

        _currentHealth -= damage;
        _lastDamageTime = Time.time;

        // Физика
        _rb.AddForce(hitDirection * force, ForceMode2D.Impulse);

        // Эффекты
        _hitEffect?.Play();
        AudioSource.PlayClipAtPoint(_hitSound, transform.position);

        if (_currentHealth <= 0)
            Die();
    }

    private void Die()
    {
        IsAlive = false;
        Debug.Log("Игрок умер!");
        // Дополнительные действия (респавн, экран смерти...)
    }
}
