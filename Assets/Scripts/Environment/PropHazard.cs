using UnityEngine;

/// <summary>
/// Contact damage for spikes, rotating blades, electrified scrap and similar hazards.
/// </summary>
public class PropHazard : MonoBehaviour
{
    [SerializeField, Min(0f)] private float _damage = 15f;
    [SerializeField, Min(0f)] private float _knockback = 4f;
    [SerializeField, Min(0f)] private float _damageCooldown = 0.75f;

    private float _nextDamageTime;

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryDamage(collision.collider);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryDamage(other);
    }

    private void TryDamage(Collider2D other)
    {
        if (Time.time < _nextDamageTime || other == null)
            return;

        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
        if (player == null || !player.IsAlive)
            return;

        Vector2 direction = ((Vector2)player.transform.position - (Vector2)transform.position).normalized;
        player.TakeDamage(_damage, direction, _knockback);
        _nextDamageTime = Time.time + _damageCooldown;
    }
}