using UnityEngine;

/// <summary>Collectible score item. Configure its point value on the prefab.</summary>
[RequireComponent(typeof(Collider2D))]
public class ScorePickup : MonoBehaviour
{
    [SerializeField, Min(1)] private int _points = 100;
    [SerializeField] private bool _destroyAfterCollection = true;
    [SerializeField, Min(0f)] private float _rotationSpeed = 100f;
    [SerializeField, Min(0f)] private float _bobAmplitude = 0.08f;
    [SerializeField, Min(0f)] private float _bobFrequency = 2.5f;

    private Vector3 _startPosition;
    private bool _collected;

    private void Awake()
    {
        Collider2D trigger = GetComponent<Collider2D>();
        trigger.isTrigger = true;
        _startPosition = transform.position;
    }

    private void Update()
    {
        transform.Rotate(0f, 0f, _rotationSpeed * Time.deltaTime);
        Vector3 position = _startPosition;
        position.y += Mathf.Sin(Time.time * _bobFrequency) * _bobAmplitude;
        transform.position = position;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_collected) return;
        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
        if (player == null || !player.IsAlive) return;

        ScoreManager manager = ScoreManager.Instance;
        if (manager == null) manager = FindObjectOfType<ScoreManager>();
        if (manager == null)
        {
            Debug.LogWarning("ScorePickup found the player, but no ScoreManager exists.", this);
            return;
        }

        _collected = true;
        manager.AddScore(_points, transform.position);
        if (_destroyAfterCollection) Destroy(gameObject);
    }
}