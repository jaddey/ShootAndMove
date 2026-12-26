using UnityEngine;

/// <summary>
/// Bullet lifetime only. ProjectileDamage owns all collision handling and damage.
/// </summary>
public class Bullet : MonoBehaviour
{
    [Min(0.01f)] public float lifetime = 5f;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }
}
