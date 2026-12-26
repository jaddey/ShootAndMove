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
    [SerializeField, Min(1f)] private float _maxHealth = 100f;
    [SerializeField, Min(0f)] private float _invincibilityTime = 0.5f;
    [SerializeField] private bool _enableKnockback = true;

    [Header("Health Regeneration")]
    [SerializeField] private bool _enableHealthRegeneration = false;
    [SerializeField, Min(0f)] private float _healthRegenerationDelay = 3f;
    [SerializeField, Min(0f)] private float _healthRegenerationPerSecond = 5f;

    [Header("Effects")]
    [SerializeField] private ParticleSystem _hitEffect;
    [SerializeField] private AudioClip _hitSound;
    [SerializeField, Min(0f)] private float _effectLifetime = 2f;

    [Header("Events")]
    public UnityEvent<float> OnHealthChanged;
    public UnityEvent OnDamageTaken;
    public UnityEvent OnDeath;

    private float _currentHealth;
    private float _lastDamageTime = float.NegativeInfinity;
    private Rigidbody2D _rb;
    private Collider2D[] _colliders;

    public bool IsAlive { get; private set; } = true;
    public float HealthNormalized => _maxHealth > 0f ? _currentHealth / _maxHealth : 0f;
    public float CurrentHealth => _currentHealth;
    public float MaxHealth => _maxHealth;

    private void Awake()
    {
        OnHealthChanged ??= new UnityEvent<float>();
        OnDamageTaken ??= new UnityEvent();
        OnDeath ??= new UnityEvent();

        _maxHealth = Mathf.Max(1f, _maxHealth);
        _rb = GetComponent<Rigidbody2D>();
        _colliders = GetComponents<Collider2D>();
        _currentHealth = _maxHealth;
        IsAlive = true;
        OnHealthChanged?.Invoke(HealthNormalized);

        if (GetComponent<PlayerHealthUI>() == null)
            gameObject.AddComponent<PlayerHealthUI>();

        // The score HUD is created automatically with the player.
        if (GetComponent<ScoreManager>() == null)
            gameObject.AddComponent<ScoreManager>();
    }

    private void Update()
    {
        if (!_enableHealthRegeneration || !IsAlive || _currentHealth >= _maxHealth)
            return;

        if (Time.time < _lastDamageTime + _healthRegenerationDelay)
            return;

        float previousHealth = _currentHealth;
        _currentHealth = Mathf.Min(
            _maxHealth,
            _currentHealth + _healthRegenerationPerSecond * Time.deltaTime
        );

        if (!Mathf.Approximately(previousHealth, _currentHealth))
            OnHealthChanged?.Invoke(HealthNormalized);
    }

    public void Heal(float amount)
    {
        if (!IsAlive || amount <= 0f) return;
        float previousHealth = _currentHealth;
        _currentHealth = Mathf.Min(_maxHealth, _currentHealth + amount);
        if (!Mathf.Approximately(previousHealth, _currentHealth))
            OnHealthChanged?.Invoke(HealthNormalized);
    }

    public void TakeDamage(float damage, Vector2 hitDirection, float force)
    {
        if (!IsAlive || damage <= 0f || Time.time < _lastDamageTime + _invincibilityTime)
            return;

        _currentHealth = Mathf.Max(0f, _currentHealth - damage);
        _lastDamageTime = Time.time;

        OnHealthChanged?.Invoke(HealthNormalized);
        OnDamageTaken?.Invoke();

        if (_currentHealth <= 0f)
        {
            Die();
            return;
        }

        ApplyKnockback(hitDirection, force);
        PlayHitEffects(hitDirection);
    }

    /// <summary>Sets a precise velocity away from a hazard, independent of current movement.</summary>
    public void ApplyForcedKnockback(Vector2 direction, float speed)
    {
        if (!IsAlive || _rb == null || speed <= 0f || direction.sqrMagnitude < 0.0001f)
            return;

        _rb.velocity = direction.normalized * speed;
    }

    private void ApplyKnockback(Vector2 direction, float force)
    {
        if (!_enableKnockback || _rb == null || force <= 0f)
            return;

        _rb.AddForce(direction.normalized * force, ForceMode2D.Impulse);
    }

    private void PlayHitEffects(Vector2 direction)
    {
        if (_hitEffect != null)
        {
            Quaternion rotation = direction.sqrMagnitude > Mathf.Epsilon
                ? Quaternion.LookRotation(Vector3.forward, direction)
                : Quaternion.identity;
            ParticleSystem effect = Instantiate(_hitEffect, transform.position, rotation);
            Destroy(effect.gameObject, _effectLifetime);
        }

        if (_hitSound != null)
            AudioSource.PlayClipAtPoint(_hitSound, transform.position);
    }

    private void Die()
    {
        if (!IsAlive)
            return;

        IsAlive = false;

        PlayerController controller = GetComponent<PlayerController>();
        if (controller != null)
            controller.enabled = false;

        PlayerShooting shooting = GetComponent<PlayerShooting>();
        if (shooting != null)
            shooting.enabled = false;

        if (_rb != null)
        {
            _rb.velocity = Vector2.zero;
            _rb.angularVelocity = 0f;
            _rb.simulated = false;
        }

        foreach (Collider2D playerCollider in _colliders)
        {
            if (playerCollider != null)
                playerCollider.enabled = false;
        }

        // Show the game-over screen before notifying optional listeners.
        GameOverMenu.Show();
        OnDeath?.Invoke();
    }
}
