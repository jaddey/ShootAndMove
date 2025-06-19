using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class DestructibleObject : MonoBehaviour, IDamageable
{
    [Header("Health")]
    public float maxHealth = 100f;
    private float _currentHealth;

    private ObjectHitRotation _rotationController; // Ссылка на твой скрипт вращения
    private Rigidbody2D _rb;

    public bool IsAlive => _currentHealth > 0;

    void Start()
    {
        _currentHealth = maxHealth;
        _rb = GetComponent<Rigidbody2D>();
        _rotationController = GetComponentInChildren<ObjectHitRotation>();
    }

    public void TakeDamage(float damage, Vector2 hitDirection, float force)
    {
        if (!IsAlive) return;

        _currentHealth -= damage;

        // Применяем физику из ObjectController
        if (_rotationController != null)
        {
            _rotationController.AddRotationImpulse(hitDirection, force);
        }
        _rb.AddForce(hitDirection * force, ForceMode2D.Impulse);

        if (!IsAlive) Destroy(gameObject);
    }
}
