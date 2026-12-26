using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Lives on the same GameObject as the electric segment's trigger collider and
/// Rigidbody2D so Unity reliably delivers 2D trigger callbacks to it.
/// </summary>
[RequireComponent(typeof(Collider2D), typeof(Rigidbody2D))]
public class ElectricFenceDamageTrigger : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float _damageCooldown = 1.1f;
    private ElectricFenceTower _owner;
    private readonly Dictionary<PlayerHealth, float> _nextDamageTime = new Dictionary<PlayerHealth, float>();

    public void Initialize(ElectricFenceTower owner)
    {
        _owner = owner;
    }

    private void OnTriggerEnter2D(Collider2D other) { TryShock(other); }
    private void OnTriggerStay2D(Collider2D other) { TryShock(other); }

    private void TryShock(Collider2D other)
    {
        if (_owner == null || other == null) return;

        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
        if (player == null || !player.IsAlive) return;

        float nextTime;
        if (_nextDamageTime.TryGetValue(player, out nextTime) && Time.time < nextTime) return;

        _owner.ShockPlayer(player);
        _nextDamageTime[player] = Time.time + _damageCooldown;
    }
}
