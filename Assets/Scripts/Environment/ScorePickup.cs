using UnityEngine;

/// <summary>Collectible score item. Collection is idempotent and always removes the pickup.</summary>
[RequireComponent(typeof(Collider2D))]
public class ScorePickup : MonoBehaviour
{
    [SerializeField, Min(1)] private int _points = 100;
    [SerializeField, Min(0f)] private float _rotationSpeed = 100f;
    [SerializeField, Min(0f)] private float _bobAmplitude = 0.08f;
    [SerializeField, Min(0f)] private float _bobFrequency = 2.5f;

    private Vector3 _startPosition;
    private bool _collected;
    private Collider2D _pickupCollider;

    private void Awake()
    {
        _pickupCollider = GetComponent<Collider2D>();
        _pickupCollider.isTrigger = true;
        _startPosition = transform.position;
    }

    private void Update()
    {
        transform.Rotate(0f, 0f, _rotationSpeed * Time.deltaTime);
        Vector3 position = _startPosition;
        position.y += Mathf.Sin(Time.time * _bobFrequency) * _bobAmplitude;
        transform.position = position;
    }

    private void OnTriggerEnter2D(Collider2D other) => TryCollect(other);
    private void OnTriggerStay2D(Collider2D other) => TryCollect(other);
    private void OnCollisionEnter2D(Collision2D collision) => TryCollect(collision.collider);

    private void TryCollect(Collider2D other)
    {
        if (_collected || other == null) return;

        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
        if (player == null || !player.IsAlive) return;

        _collected = true;
        if (_pickupCollider != null)
            _pickupCollider.enabled = false;

        ScoreManager manager = ScoreManager.EnsureInstance();
        if (manager != null)
            manager.AddScore(_points, transform.position);
        else
            Debug.LogError("Could not create ScoreManager; collectible will still be removed.", this);

        GameAudio.PlayPickup(transform.position);

        // Collection must not depend on the HUD or audio being available.
        Destroy(gameObject);
    }
}
