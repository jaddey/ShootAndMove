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
        // A medkit is worth bonus points only when collected at completely full health.
        bool collectedAtFullHealth = player.CurrentHealth >= player.MaxHealth - 0.001f;
        player.Heal(healAmount);
        if (collectedAtFullHealth)
            ScoreManager.EnsureInstance().AddScore(50, transform.position);
        GameAudio.PlayPickup(transform.position);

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
        GameAudio.PlayImpact(GameAudio.ImpactKind.Medkit, transform.position);
        if (breakVisualPrefab != null)
        {
            GameObject visual = Instantiate(breakVisualPrefab, transform.position, transform.rotation);
            foreach (Transform fragment in visual.transform)
            {
                Rigidbody2D fragmentBody = fragment.GetComponent<Rigidbody2D>();
                if (fragmentBody == null) fragmentBody = fragment.gameObject.AddComponent<Rigidbody2D>();
                fragmentBody.gravityScale = 0f;
                fragmentBody.AddForce(Random.insideUnitCircle.normalized * Random.Range(1.5f, 3.5f), ForceMode2D.Impulse);
                fragmentBody.AddTorque(Random.Range(-120f, 120f), ForceMode2D.Impulse);
            }
            Destroy(visual, visualLifetime);
        }
        Destroy(gameObject);
    }
}