using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Основное")]
    public float damage = 10f;            // Урон
    public float impactForce = 5f;       // Сила отдачи
    public float destroyDelay = 0.1f;    // Задержка уничтожения
    public float lifetime = 5f;          // Время жизни

    [Header("Визуал")]
    public GameObject mesh;              // 3D модель

    private bool _hasCollided;

    void Start()
    {
        Destroy(gameObject, lifetime);   // Автоуничтожение
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (_hasCollided) return;

        _hasCollided = true;

        // Наносим урон, если объект повреждяемый
        if (collision.gameObject.TryGetComponent<IDamageable>(out var target))
        {
            Vector2 hitDirection = (collision.transform.position - transform.position).normalized;
            target.TakeDamage(damage, hitDirection, impactForce);
        }

        // Отключаем визуал и физику
        if (mesh != null) mesh.SetActive(false);
        GetComponent<Rigidbody2D>().simulated = false;

        Destroy(gameObject, destroyDelay);
    }
}