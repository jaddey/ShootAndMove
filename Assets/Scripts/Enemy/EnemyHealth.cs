using UnityEngine;

/// <summary>Enemy health with an automatically generated world-space health bar.</summary>
public class EnemyHealth : MonoBehaviour, IDamageable
{
    [Header("Health Settings")]
    [SerializeField, Min(1f)] private float _maxHealth = 100f;
    [SerializeField] private Vector3 _healthBarOffset = new Vector3(0f, 1.1f, 0f);
    [SerializeField, Min(0.1f)] private float _healthBarWidth = 1f;
    [SerializeField, Min(0.03f)] private float _healthBarHeight = 0.1f;
    [SerializeField] private bool _hideHealthBarAtFullHealth = false;

    private float _currentHealth;
    private Transform _barRoot;
    private Transform _fillTransform;
    private SpriteRenderer _barBackground;
    private SpriteRenderer _barFill;

    private static Sprite _whiteSprite;
    private static Material _barMaterial;

    public bool IsAlive { get; private set; } = true;
    public float HealthNormalized => _maxHealth > 0f ? Mathf.Clamp01(_currentHealth / _maxHealth) : 0f;

    private void Awake()
    {
        _maxHealth = Mathf.Max(1f, _maxHealth);
        _currentHealth = _maxHealth;
        CreateHealthBar();
    }

    private void LateUpdate()
    {
        if (_barRoot == null) return;
        _barRoot.position = transform.position + _healthBarOffset;
        // Match the camera orientation, not the enemy rotation, so the bar stays
        // parallel to the bottom edge of the screen even while the enemy turns.
        Camera cam = Camera.main;
        _barRoot.rotation = cam != null ? cam.transform.rotation : Quaternion.identity;
        UpdateHealthBar();
    }

    public void TakeDamage(float damage, Vector2 hitDirection, float force)
    {
        if (!IsAlive || damage <= 0f) return;

        _currentHealth = Mathf.Max(0f, _currentHealth - damage);
        Enemy enemy = GetComponent<Enemy>();
        if (enemy != null)
            enemy.AlertFromDamage();
        UpdateHealthBar();

        if (_currentHealth <= 0f)
            Die();
    }

    private void CreateHealthBar()
    {
        GameObject root = new GameObject("Enemy Health Bar");
        _barRoot = root.transform;
        _barRoot.SetParent(transform, false);
        _barRoot.localPosition = _healthBarOffset;
        _barRoot.localRotation = Quaternion.identity;

        _barBackground = CreateBarPart("Background", _barRoot, new Color(0.12f, 0.04f, 0.04f, 0.95f), 100);
        _barFill = CreateBarPart("Fill", _barRoot, new Color(0.18f, 0.9f, 0.16f, 1f), 101);
        _fillTransform = _barFill.transform;

        _barBackground.transform.localPosition = Vector3.zero;
        _barBackground.transform.localScale = new Vector3(_healthBarWidth, _healthBarHeight, 1f);
        _fillTransform.localPosition = new Vector3(-_healthBarWidth * 0.5f, 0f, -0.01f);
        _fillTransform.localScale = new Vector3(_healthBarWidth, _healthBarHeight * 0.72f, 1f);
        UpdateHealthBar();
    }

    private SpriteRenderer CreateBarPart(string objectName, Transform parent, Color color, int sortingOrder)
    {
        GameObject part = new GameObject(objectName);
        part.transform.SetParent(parent, false);
        SpriteRenderer renderer = part.AddComponent<SpriteRenderer>();
        renderer.sprite = GetWhiteSprite();
        renderer.color = color;
        renderer.sortingOrder = sortingOrder;
        renderer.sortingLayerName = "Default";
        return renderer;
    }

    private static Sprite GetWhiteSprite()
    {
        if (_whiteSprite != null) return _whiteSprite;
        Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        texture.SetPixels(new[] { Color.white, Color.white, Color.white, Color.white });
        texture.Apply();
        texture.filterMode = FilterMode.Point;
        _whiteSprite = Sprite.Create(texture, new Rect(0f, 0f, 2f, 2f), new Vector2(0.5f, 0.5f), 2f);
        _whiteSprite.name = "Runtime Health Bar Sprite";
        return _whiteSprite;
    }

    private void UpdateHealthBar()
    {
        if (_fillTransform == null) return;
        float normalized = HealthNormalized;
        _fillTransform.localScale = new Vector3(_healthBarWidth * normalized, _healthBarHeight * 0.72f, 1f);
        _fillTransform.localPosition = new Vector3(-_healthBarWidth * 0.5f + (_healthBarWidth * normalized * 0.5f), 0f, -0.01f);
        if (_barRoot != null)
            _barRoot.gameObject.SetActive(!_hideHealthBarAtFullHealth || normalized < 0.999f);
    }

    private void Die()
    {
        IsAlive = false;
        Destroy(gameObject);
    }
}