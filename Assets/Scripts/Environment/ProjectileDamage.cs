using UnityEngine;

/// <summary>
/// Added to fired bullets so they can damage IDamageable props and enemies.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class ProjectileDamage : MonoBehaviour
{
    private float _damage = 25f;
    private float _impactForce = 3f;
    private bool _spent;

    public void Initialize(float damage, float impactForce)
    {
        _damage = Mathf.Max(0f, damage);
        _impactForce = Mathf.Max(0f, impactForce);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (_spent || collision.collider == null)
            return;

        ApplyHit(collision.collider);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_spent || other == null)
            return;

        ApplyHit(other);
    }

    private void ApplyHit(Collider2D other)
    {
        IDamageable target = other.GetComponentInParent<IDamageable>();
        if (target != null && target.IsAlive)
        {
            Vector2 direction = ((Vector2)other.bounds.center - (Vector2)transform.position).normalized;
            target.TakeDamage(_damage, direction, _impactForce);
        }

        CombatVfx.Impact(other.bounds.ClosestPoint(transform.position), ((Vector2)other.bounds.center - (Vector2)transform.position).normalized);
        CombatVfx.Impact(other.bounds.ClosestPoint(transform.position), ((Vector2)other.bounds.center - (Vector2)transform.position).normalized);
        _spent = true;
        Destroy(gameObject);
    }
}