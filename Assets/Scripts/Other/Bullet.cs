using UnityEngine;

/// <summary>
/// Bullet lifetime and visual cleanup only. ProjectileDamage is the single source
/// of hit damage, avoiding duplicate damage from two collision handlers.
/// </summary>
public class Bullet : MonoBehaviour
{
    [Header("Lifetime")]
    public float destroyDelay = 0.1f;
    public float lifetime = 5f;

    [Header("Visual")]
    public GameObject mesh;

    private bool _hasCollided;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (_hasCollided) return;
        _hasCollided = true;
        if (mesh != null) mesh.SetActive(false);
        Rigidbody2D body = GetComponent<Rigidbody2D>();
        if (body != null) body.simulated = false;
        Destroy(gameObject, destroyDelay);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_hasCollided) return;
        _hasCollided = true;
        if (mesh != null) mesh.SetActive(false);
        Rigidbody2D body = GetComponent<Rigidbody2D>();
        if (body != null) body.simulated = false;
        Destroy(gameObject, destroyDelay);
    }
}
