using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Reusable physics prop for barrels, crates, metal debris and explosive containers.
/// Configure the same component differently on each prefab.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class InteractiveProp : MonoBehaviour, IDamageable
{
    [Header("Durability")]
    [SerializeField, Min(1f)] private float _maxHealth = 50f;
    [SerializeField] private bool _destroyOnZeroHealth = true;
    [SerializeField] private bool _indestructible = false;

    [Header("Impact Physics")]
    [SerializeField, Min(0f)] private float _damageImpulseMultiplier = 1f;
    [SerializeField, Min(0f)] private float _collisionDamage = 10f;
    [SerializeField, Min(0f)] private float _minimumImpactSpeed = 3f;

    [Header("Explosion (optional)")]
    [SerializeField] private bool _explodeOnDeath;
    [SerializeField, Min(0f)] private float _explosionRadius = 3f;
    [SerializeField, Min(0f)] private float _explosionDamage = 40f;
    [SerializeField, Min(0f)] private float _explosionForce = 8f;
    [SerializeField] private LayerMask _explosionLayers = ~0;

    [Header("Feedback")]
    [SerializeField] private GameObject _destroyEffect;
    [SerializeField, Min(0f)] private float _destroyEffectLifetime = 3f;
    [SerializeField] private GameObject[] _spawnOnDestroyVariants;
    [SerializeField, Min(0)] private int _spawnOnDestroyCount = 0;
    [SerializeField, Min(0f)] private float _spawnImpulse = 2f;

    private Rigidbody2D _body;
    private float _health;
    private bool _destroyed;
    private float _nextPropImpactSoundTime;
    [SerializeField, Min(0f)] private float _impactSoundThreshold = 0.8f;
    [SerializeField, Min(0f)] private float _impactSoundCooldown = 0.12f;

    public bool IsAlive => !_destroyed;
    public float HealthNormalized => _maxHealth > 0f ? _health / _maxHealth : 0f;

    private void Awake()
    {
        _body = GetComponent<Rigidbody2D>();
        _maxHealth = Mathf.Max(1f, _maxHealth);
        _health = _maxHealth;
    }

    public void TakeDamage(float damage, Vector2 hitDirection, float force)
    {
        if (_destroyed || _indestructible || damage <= 0f)
            return;

        _health = Mathf.Max(0f, _health - damage);

        if (_body != null && force > 0f && hitDirection.sqrMagnitude > Mathf.Epsilon)
            _body.AddForce(hitDirection.normalized * force * _damageImpulseMultiplier, ForceMode2D.Impulse);

        if (_health <= 0f && _destroyOnZeroHealth)
            DestroyProp();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (_destroyed)
            return;

        // Only one of the two props plays the sound, avoiding doubled collision audio.
        InteractiveProp otherProp = collision.collider.GetComponentInParent<InteractiveProp>();
        if (otherProp != null && otherProp != this
            && GetInstanceID() < otherProp.GetInstanceID()
            && collision.relativeVelocity.magnitude >= _impactSoundThreshold
            && Time.time >= _nextPropImpactSoundTime)
        {
            Vector3 hitPoint = collision.contactCount > 0
                ? (Vector3)collision.GetContact(0).point
                : transform.position;
            GameAudio.PlayImpact(GetImpactKind(), hitPoint);
            _nextPropImpactSoundTime = Time.time + _impactSoundCooldown;
        }

        if (collision.relativeVelocity.magnitude < _minimumImpactSpeed)
            return;

        PlayerHealth player = collision.collider.GetComponentInParent<PlayerHealth>();
        if (player == null || !player.IsAlive)
            return;

        Vector2 direction = ((Vector2)player.transform.position - (Vector2)transform.position).normalized;
        player.TakeDamage(_collisionDamage, direction, collision.relativeVelocity.magnitude);
    }

    private GameAudio.ImpactKind GetImpactKind()
    {
        string objectName = gameObject.name.ToLowerInvariant();

        if (objectName.Contains("barrel") || objectName.Contains("metal") ||
            objectName.Contains("reinforced"))
            return GameAudio.ImpactKind.Metal;

        if (objectName.Contains("flask") || objectName.Contains("glass"))
            return GameAudio.ImpactKind.Glass;

        return GameAudio.ImpactKind.Wood;
    }

    private void DestroyProp()
    {
        if (_destroyed)
            return;

        _destroyed = true;

        if (_explodeOnDeath)
        {
            GameAudio.PlayExplosion(transform.position);
            CombatVfx.Explosion(transform.position, _explosionRadius);
            Explode();
        }
        SpawnDestroyObjects();

        if (_destroyEffect != null)
        {
            GameObject effect = Instantiate(_destroyEffect, transform.position, Quaternion.identity);
            Destroy(effect, _destroyEffectLifetime);
        }

        Destroy(gameObject);
    }

    private void SpawnDestroyObjects()
    {
        if (_spawnOnDestroyCount <= 0) return;
        int validVariants = 0;
        if (_spawnOnDestroyVariants != null)
            for (int i = 0; i < _spawnOnDestroyVariants.Length; i++)
                if (_spawnOnDestroyVariants[i] != null) validVariants++;

        for (int i = 0; i < _spawnOnDestroyCount; i++)
        {
            Vector2 direction = Random.insideUnitCircle.normalized;
            GameObject piece = null;
            if (validVariants > 0)
            {
                int pick = Random.Range(0, validVariants);
                for (int j = 0; j < _spawnOnDestroyVariants.Length; j++)
                {
                    if (_spawnOnDestroyVariants[j] == null) continue;
                    if (pick-- == 0) { piece = Instantiate(_spawnOnDestroyVariants[j], transform.position, Quaternion.Euler(0f, 0f, Random.Range(0f, 360f))); break; }
                }
            }
            else
            {
                piece = GameObject.CreatePrimitive(PrimitiveType.Cube);
                piece.name = "Runtime Wood Debris";
                piece.transform.position = transform.position;
                piece.transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
                piece.transform.localScale = new Vector3(Random.Range(0.55f, 1.1f), Random.Range(0.25f, 0.65f), 0.18f);
                Collider oldCollider = piece.GetComponent<Collider>();
                if (oldCollider != null) Destroy(oldCollider);
                piece.AddComponent<BoxCollider2D>();
                piece.AddComponent<Rigidbody2D>().gravityScale = 0f;
                Renderer renderer = piece.GetComponent<Renderer>();
                if (renderer != null) renderer.material.color = new Color(0.48f, 0.29f, 0.12f);
                Destroy(piece, 4f);
            }
            Rigidbody2D pieceBody = piece != null ? piece.GetComponent<Rigidbody2D>() : null;
            if (pieceBody != null) pieceBody.AddForce(direction * _spawnImpulse, ForceMode2D.Impulse);
        }
    }

    private void Explode()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, _explosionRadius, _explosionLayers);
        HashSet<IDamageable> damagedTargets = new HashSet<IDamageable>();
        HashSet<Rigidbody2D> pushedBodies = new HashSet<Rigidbody2D>();
        foreach (Collider2D hit in hits)
        {
            if (hit == null || hit.transform == transform || hit.transform.IsChildOf(transform)) continue;
            Vector2 offset = (Vector2)hit.bounds.center - (Vector2)transform.position;
            float distance = offset.magnitude;
            float falloff = _explosionRadius > 0f ? 1f - Mathf.Clamp01(distance / _explosionRadius) : 1f;
            Vector2 direction = distance > Mathf.Epsilon ? offset / distance : Vector2.up;
            IDamageable damageable = hit.GetComponentInParent<IDamageable>();
            PlayerHealth player = damageable as PlayerHealth;

            if (damageable != null && damageable.IsAlive && damagedTargets.Add(damageable))
            {
                // Apply damage separately from the blast impulse to avoid double knockback.
                damageable.TakeDamage(_explosionDamage * falloff, direction, 0f);

                if (player != null)
                    player.ApplyForcedKnockback(direction, _explosionForce * falloff);
            }

            Rigidbody2D hitBody = hit.attachedRigidbody;
            if (hitBody == null)
                hitBody = hit.GetComponentInParent<Rigidbody2D>();

            if (hitBody != null && hitBody != _body && hitBody.bodyType == RigidbodyType2D.Dynamic
                && pushedBodies.Add(hitBody) && player == null)
            {
                // Use a distance-scaled velocity change so heavy crates are visibly
                // pushed too; impulse alone was barely noticeable on high-mass props.
                hitBody.velocity += direction * (_explosionForce * 0.8f * falloff);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (!_explodeOnDeath)
            return;

        Gizmos.color = new Color(1f, 0.35f, 0.05f, 0.8f);
        Gizmos.DrawWireSphere(transform.position, _explosionRadius);
    }
}