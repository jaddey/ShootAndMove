using System.Collections.Generic;
using UnityEngine;

/// <summary>Damages any IDamageable actor standing in a spilled-liquid trigger.</summary>
[RequireComponent(typeof(Collider2D))]
public class LiquidPoolHazard : MonoBehaviour
{
    [SerializeField, Min(0f)] private float damagePerTick = 8f;
    [SerializeField, Min(0.05f)] private float tickInterval = 0.5f;
    [SerializeField, Min(0f)] private float lifetime = 8f;
    private readonly Dictionary<IDamageable, float> nextDamage = new Dictionary<IDamageable, float>();

    private void Awake()
    {
        Collider2D trigger = GetComponent<Collider2D>();
        trigger.isTrigger = true;
        if (lifetime > 0f) Destroy(gameObject, lifetime);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        IDamageable target = other.GetComponentInParent<IDamageable>();
        if (target == null || !target.IsAlive) return;
        float next;
        if (nextDamage.TryGetValue(target, out next) && Time.time < next) return;
        Vector2 direction = ((Vector2)other.bounds.center - (Vector2)transform.position).normalized;
        target.TakeDamage(damagePerTick, direction, 0f);
        nextDamage[target] = Time.time + tickInterval;
    }
}