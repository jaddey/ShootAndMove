using UnityEngine;

/// <summary>Optional lifetime for non-damageable visual fragments.</summary>
public class TimedDebris : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float lifetime = 3f;
    private void Start() { Destroy(gameObject, lifetime); }
}