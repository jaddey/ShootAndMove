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

        Vector3 impactPosition = other.bounds.ClosestPoint(transform.position);
        Vector2 impactDirection = ((Vector2)other.bounds.center - (Vector2)transform.position).normalized;
        CombatVfx.Impact(impactPosition, impactDirection);
        GameAudio.ImpactKind impactKind = GameAudio.ImpactKind.Generic;
        if (other.GetComponentInParent<HealthPickup>() != null)
            impactKind = GameAudio.ImpactKind.Medkit;
        else if (other.GetComponentInParent<EnemyHealth>() != null)
            impactKind = GameAudio.ImpactKind.Enemy;
        else if (other.GetComponentInParent<InteractiveProp>() != null)
        {
            string targetName = other.transform.root.name.ToLowerInvariant();
            if (targetName.Contains("barrel") || targetName.Contains("metal") || targetName.Contains("reinforced"))
                impactKind = GameAudio.ImpactKind.Metal;
            else if (targetName.Contains("flask") || targetName.Contains("glass"))
                impactKind = GameAudio.ImpactKind.Glass;
            else
                impactKind = GameAudio.ImpactKind.Wood;
        }
        GameAudio.PlayImpact(impactKind, impactPosition);
        _spent = true;
        Destroy(gameObject);
    }
}