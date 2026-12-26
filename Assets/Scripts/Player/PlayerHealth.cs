using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public interface IDamageable
{
    void TakeDamage(float damage, Vector2 hitDirection, float force);
    bool IsAlive { get; }
}



public class PlayerHealth : MonoBehaviour, IDamageable
{
    [Header("Health Settings")]
    [SerializeField] private float _maxHealth = 100f;
    [SerializeField] private float _invincibilityTime = 0.5f;
    [SerializeField] private bool _enableKnockback = true;

    [Header("Effects")]
    [SerializeField] private ParticleSystem _hitEffect;
    [SerializeField] private AudioClip _hitSound;
    [SerializeField] private float _effectLifetime = 2f;

    [Header("Events")]
    public UnityEvent<float> OnHealthChanged; // Текущее здоровье (0-1)
    public UnityEvent OnDamageTaken;
    public UnityEvent OnDeath;

    private float _currentHealth;
    private float _lastDamageTime;
    private Rigidbody2D _rb;
    private Collider2D[] _colliders;

    public bool IsAlive { get; private set; } = true;
    public float HealthNormalized => _currentHealth / _maxHealth;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _colliders = GetComponents<Collider2D>();
        _currentHealth = _maxHealth;
    }

    public void TakeDamage(float damage, Vector2 hitDirection, float force)
    {
        if (!CanTakeDamage()) return;

        ApplyDamage(damage);
        ApplyKnockback(hitDirection, force);
        PlayHitEffects(hitDirection);
        CheckDeath();
    }

    private bool CanTakeDamage()
    {
        return IsAlive && Time.time >= _lastDamageTime + _invincibilityTime;
    }

    private void ApplyDamage(float damage)
    {
        _currentHealth = Mathf.Max(0, _currentHealth - damage);
        _lastDamageTime = Time.time;
        OnHealthChanged?.Invoke(HealthNormalized);
        OnDamageTaken?.Invoke();
    }

    private void ApplyKnockback(Vector2 direction, float force)
    {
        if (!_enableKnockback || _rb == null) return;

        _rb.velocity = Vector2.zero;
        _rb.AddForce(direction.normalized * force, ForceMode2D.Impulse);
    }

    private void PlayHitEffects(Vector2 direction)
    {
        if (_hitEffect != null)
        {
            var effect = Instantiate(_hitEffect, transform.position,
                Quaternion.LookRotation(Vector3.forward, direction));
            Destroy(effect.gameObject, _effectLifetime);
        }

        if (_hitSound != null)
        {
            AudioSource.PlayClipAtPoint(_hitSound, transform.position);
        }
    }

    private void CheckDeath()
    {
        if (_currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        IsAlive = false;
        OnDeath?.Invoke();
        Debug.Log("Player died!");
    }

}