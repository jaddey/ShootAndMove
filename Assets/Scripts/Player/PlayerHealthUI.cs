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
    private RectTransform _fillRect;
    private GameObject _canvasObject;

    private void Awake()
    {
        _health = GetComponent<PlayerHealth>();
        CreateHealthBar();
    }

    private void Start()
    {
        if (_health == null)
            return;

        if (_health.OnHealthChanged != null)
            _health.OnHealthChanged.AddListener(UpdateHealthBar);

        UpdateHealthBar(_health.HealthNormalized);
    }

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

        _fillRect = fillObject.GetComponent<RectTransform>();
        _fillRect.anchorMin = new Vector2(0f, 0f);
        _fillRect.anchorMax = new Vector2(1f, 1f);
        _fillRect.pivot = new Vector2(0f, 0.5f);
        _fillRect.offsetMin = Vector2.zero;
        _fillRect.offsetMax = Vector2.zero;

        Image fillImage = fillObject.GetComponent<Image>();
        fillImage.color = _healthColor;
        fillImage.type = Image.Type.Simple;
    }

    private void UpdateHealthBar(float normalizedHealth)
    {
        if (_fillRect == null)
            return;

        float amount = Mathf.Clamp01(normalizedHealth);
        _fillRect.anchorMax = new Vector2(amount, 1f);
        _fillRect.offsetMax = Vector2.zero;
    }

    private void OnDestroy()
    {
        if (_health != null && _health.OnHealthChanged != null)
            _health.OnHealthChanged.RemoveListener(UpdateHealthBar);

        if (_canvasObject != null)
            Destroy(_canvasObject);
    }
}