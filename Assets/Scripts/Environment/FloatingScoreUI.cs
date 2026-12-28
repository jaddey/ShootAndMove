using UnityEngine;
using UnityEngine.UI;

/// <summary>Moves a screen-space score popup smoothly upward while fading it out.</summary>
[RequireComponent(typeof(RectTransform), typeof(Text), typeof(CanvasGroup))]
public class FloatingScoreUI : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float _lifetime = 1.1f;
    [SerializeField, Min(0f)] private float _riseDistance = 95f;
    private RectTransform _rect;
    private CanvasGroup _group;
    private Vector2 _startPosition;
    private float _elapsed;

    private void Awake()
    {
        _rect = GetComponent<RectTransform>();
        _group = GetComponent<CanvasGroup>();
    }

    private void Start()
    {
        // Start runs after ScoreManager has assigned the popup's screen position.
        _startPosition = _rect.anchoredPosition;
    }

    private void Update()
    {
        _elapsed += Time.unscaledDeltaTime;
        float t = Mathf.Clamp01(_elapsed / _lifetime);
        float eased = 1f - Mathf.Pow(1f - t, 3f);
        _rect.anchoredPosition = _startPosition + Vector2.up * (_riseDistance * eased);
        _rect.localScale = Vector3.one * (1f + 0.12f * Mathf.Sin(Mathf.Clamp01(t * 5f) * Mathf.PI));
        _group.alpha = 1f - t;
        if (t >= 1f) Destroy(gameObject);
    }
}