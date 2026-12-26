using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(PlayerHealth))]
public class PlayerHealthUI : MonoBehaviour
{
    [Header("Appearance")]
    [SerializeField] private Vector2 _barSize = new Vector2(220f, 18f);
    [SerializeField] private Vector2 _screenPadding = new Vector2(24f, 24f);
    [SerializeField] private Color _backgroundColor = new Color(0.12f, 0.12f, 0.12f, 0.85f);
    [SerializeField] private Color _healthColor = new Color(0.2f, 0.85f, 0.25f, 1f);

    private PlayerHealth _health;
    private Image _fill;
    private GameObject _canvasObject;

    private void Awake()
    {
        _health = GetComponent<PlayerHealth>();
        CreateHealthBar();
    }

    // Start runs after every scene object's Awake, so PlayerHealth has initialized its events.
    private void Start()
    {
        if (_health == null)
            return;

        _health.OnHealthChanged.AddListener(UpdateHealthBar);
        UpdateHealthBar(_health.HealthNormalized);
    }

    // Keep the display correct even if another script changes health without raising the event.
    private void LateUpdate()
    {
        if (_health != null)
            UpdateHealthBar(_health.HealthNormalized);
    }

    private void CreateHealthBar()
    {
        _canvasObject = new GameObject("Player Health Canvas");
        Canvas canvas = _canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;

        CanvasScaler scaler = _canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        _canvasObject.AddComponent<GraphicRaycaster>();

        GameObject backgroundObject = new GameObject("Health Bar Background", typeof(RectTransform), typeof(Image));
        backgroundObject.transform.SetParent(_canvasObject.transform, false);

        RectTransform backgroundRect = backgroundObject.GetComponent<RectTransform>();
        backgroundRect.anchorMin = new Vector2(0f, 1f);
        backgroundRect.anchorMax = new Vector2(0f, 1f);
        backgroundRect.pivot = new Vector2(0f, 1f);
        backgroundRect.anchoredPosition = new Vector2(_screenPadding.x, -_screenPadding.y);
        backgroundRect.sizeDelta = _barSize;
        backgroundObject.GetComponent<Image>().color = _backgroundColor;

        GameObject fillObject = new GameObject("Health Bar Fill", typeof(RectTransform), typeof(Image));
        fillObject.transform.SetParent(backgroundObject.transform, false);

        RectTransform fillRect = fillObject.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;

        _fill = fillObject.GetComponent<Image>();
        _fill.color = _healthColor;
        _fill.type = Image.Type.Filled;
        _fill.fillMethod = Image.FillMethod.Horizontal;
        _fill.fillOrigin = (int)Image.OriginHorizontal.Left;
        _fill.fillAmount = 1f;
    }

    private void UpdateHealthBar(float normalizedHealth)
    {
        if (_fill != null)
            _fill.fillAmount = Mathf.Clamp01(normalizedHealth);
    }

    private void OnDestroy()
    {
        if (_health != null && _health.OnHealthChanged != null)
            _health.OnHealthChanged.RemoveListener(UpdateHealthBar);

        if (_canvasObject != null)
            Destroy(_canvasObject);
    }
}