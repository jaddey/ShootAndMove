using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class DestructibleObject : MonoBehaviour, IDamageable
{
    [Header("Health")]
    [SerializeField, Min(1f)] private float maxHealth = 100f;

    private float _currentHealth;
    private ObjectHitRotation _rotationController;
    private Rigidbody2D _rb;

    public bool IsAlive => _currentHealth > 0f;

    private void Awake()
    {
        _currentHealth = Mathf.Max(1f, maxHealth);
        _rb = GetComponent<Rigidbody2D>();
        _rotationController = GetComponentInChildren<ObjectHitRotation>();
    }

    public void TakeDamage(float damage, Vector2 hitDirection, float force)
    {
        if (!IsAlive || damage <= 0f)
            return;

        _currentHealth = Mathf.Max(0f, _currentHealth - damage);

        if (_rotationController != null)
            _rotationController.AddRotationImpulse(hitDirection, force);

        _rb.AddForce(hitDirection.normalized * force, ForceMode2D.Impulse);

        if (!IsAlive)
            Destroy(gameObject);
    }
}
