using UnityEngine;
using UnityEngine.UI;

/// <summary>Persistent run score, visible screen-space HUD and animated pickup popups.</summary>
[DisallowMultipleComponent]
public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [SerializeField] private int _startingScore;
    private int _score;
    private Text _scoreText;
    private Canvas _canvas;

    public int Score => _score;

    public static ScoreManager EnsureInstance()
    {
        if (Instance != null) return Instance;
        ScoreManager found = FindObjectOfType<ScoreManager>();
        if (found != null) return found;
        GameObject managerObject = new GameObject("Score Manager");
        return managerObject.AddComponent<ScoreManager>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        _score = Mathf.Max(0, _startingScore);
        DontDestroyOnLoad(gameObject);
        CreateScoreDisplay();
        RefreshDisplay();
    }

    public void AddScore(int amount) => AddScore(amount, transform.position);

    public void AddScore(int amount, Vector3 worldPosition)
    {
        if (amount <= 0) return;
        _score += amount;
        RefreshDisplay();
        CreateFloatingScore(amount, worldPosition);
    }

    private void CreateScoreDisplay()
    {
        GameObject canvasObject = new GameObject("Score HUD");
        DontDestroyOnLoad(canvasObject);
        _canvas = canvasObject.AddComponent<Canvas>();
        _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        _canvas.overrideSorting = true;
        _canvas.sortingOrder = 32760;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject panel = new GameObject("Score Panel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvasObject.transform, false);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(1f, 1f);
        panelRect.anchorMax = new Vector2(1f, 1f);
        panelRect.pivot = new Vector2(1f, 1f);
        panelRect.anchoredPosition = new Vector2(-24f, -24f);
        panelRect.sizeDelta = new Vector2(320f, 82f);
        Image panelImage = panel.GetComponent<Image>();
        panelImage.color = new Color(0.015f, 0.025f, 0.045f, 0.96f);
        panelImage.raycastTarget = false;

        GameObject label = new GameObject("Score", typeof(RectTransform), typeof(Text), typeof(Outline));
        label.transform.SetParent(panel.transform, false);
        RectTransform rect = label.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(12f, 4f);
        rect.offsetMax = new Vector2(-12f, -4f);

        _scoreText = label.GetComponent<Text>();
        Font font = GetRuntimeFont();
        _scoreText.font = font;
        _scoreText.fontSize = 38;
        _scoreText.fontStyle = FontStyle.Bold;
        _scoreText.alignment = TextAnchor.MiddleRight;
        _scoreText.color = new Color(1f, 0.88f, 0.25f, 1f);
        _scoreText.raycastTarget = false;
        Outline outline = label.GetComponent<Outline>();
        outline.effectColor = Color.black;
        outline.effectDistance = new Vector2(2f, -2f);
    }

    private void CreateFloatingScore(int amount, Vector3 worldPosition)
    {
        if (_canvas == null) return;
        GameObject popup = new GameObject("Floating Score +" + amount,
            typeof(RectTransform), typeof(Text), typeof(Outline), typeof(CanvasGroup), typeof(FloatingScoreUI));
        popup.transform.SetParent(_canvas.transform, false);
        RectTransform rect = popup.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(240f, 70f);
        Vector3 screen = Camera.main != null
            ? Camera.main.WorldToScreenPoint(worldPosition)
            : new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 0f);
        rect.position = screen;

        Text text = popup.GetComponent<Text>();
        text.font = GetRuntimeFont();
        text.text = "+" + amount;
        text.fontSize = 42;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = new Color(1f, 0.86f, 0.2f, 1f);
        text.raycastTarget = false;
        Outline outline = popup.GetComponent<Outline>();
        outline.effectColor = new Color(0.12f, 0.07f, 0.01f, 1f);
        outline.effectDistance = new Vector2(2f, -2f);
    }

    private static Font GetRuntimeFont()
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        if (font == null) font = Font.CreateDynamicFontFromOSFont("Arial", 40);
        return font;
    }

    private void RefreshDisplay()
    {
        if (_scoreText != null)
            _scoreText.text = "SCORE  " + _score.ToString("N0");
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}