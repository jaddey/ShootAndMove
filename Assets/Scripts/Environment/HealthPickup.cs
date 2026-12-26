using UnityEngine;

/// <summary>Destructible medkit: heals the player on contact, but breaks when shot.</summary>
public class HealthPickup : MonoBehaviour, IDamageable
{
    [SerializeField, Min(1f)] private float health = 25f;
    [SerializeField, Min(1f)] private float healAmount = 30f;
    [SerializeField] private GameObject breakVisualPrefab;
    [SerializeField, Min(0f)] private float visualLifetime = 3f;
    private bool broken;

    public bool IsAlive => !broken;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (broken) return;
        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
        if (player == null || !player.IsAlive) return;
        player.Heal(healAmount);
        broken = true;
        Destroy(gameObject);
    }

    public void TakeDamage(float damage, Vector2 hitDirection, float force)
    {
        if (broken || damage <= 0f) return;
        health -= damage;
        Rigidbody2D body = GetComponent<Rigidbody2D>();
        if (body != null && force > 0f) body.AddForce(hitDirection.normalized * force, ForceMode2D.Impulse);
        if (health > 0f) return;
        broken = true;
        if (breakVisualPrefab != null)
        {
            GameObject visual = Instantiate(breakVisualPrefab, transform.position, transform.rotation);
            Destroy(visual, visualLifetime);
        }
        Destroy(gameObject);
    }
}