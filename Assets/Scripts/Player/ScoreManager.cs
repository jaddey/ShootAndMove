using UnityEngine;
using UnityEngine.UI;

/// <summary>Tracks the run score, creates a visible HUD and floating pickup feedback.</summary>
[DisallowMultipleComponent]
public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [SerializeField] private int _startingScore;
    private int _score;
    private Text _scoreText;
    private Canvas _canvas;

    public int Score => _score;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        _score = Mathf.Max(0, _startingScore);
        CreateScoreDisplay();
        RefreshDisplay();
    }

    public void AddScore(int amount)
    {
        AddScore(amount, transform.position);
    }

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
        canvasObject.transform.SetParent(null);
        _canvas = canvasObject.AddComponent<Canvas>();
        _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        _canvas.overrideSorting = true;
        _canvas.sortingOrder = 100;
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
        panelRect.sizeDelta = new Vector2(300f, 76f);
        Image panelImage = panel.GetComponent<Image>();
        panelImage.color = new Color(0.025f, 0.04f, 0.07f, 0.88f);
        panelImage.raycastTarget = false;

        GameObject label = new GameObject("Score", typeof(RectTransform), typeof(Text), typeof(Outline));
        label.transform.SetParent(panel.transform, false);
        RectTransform rect = label.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(12f, 4f);
        rect.offsetMax = new Vector2(-12f, -4f);

        _scoreText = label.GetComponent<Text>();
        Font font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        if (font == null)
            font = Font.CreateDynamicFontFromOSFont(new[] { "Arial", "Liberation Sans", "DejaVu Sans" }, 34);
        _scoreText.font = font;
        _scoreText.fontSize = 34;
        _scoreText.fontStyle = FontStyle.Bold;
        _scoreText.alignment = TextAnchor.MiddleRight;
        _scoreText.color = new Color(1f, 0.88f, 0.3f, 1f);
        _scoreText.horizontalOverflow = HorizontalWrapMode.Overflow;
        _scoreText.verticalOverflow = VerticalWrapMode.Overflow;
        _scoreText.raycastTarget = false;
        Outline outline = label.GetComponent<Outline>();
        outline.effectColor = Color.black;
        outline.effectDistance = new Vector2(2f, -2f);
        DontDestroyOnLoad(canvasObject);
    }

    private void CreateFloatingScore(int amount, Vector3 worldPosition)
    {
        GameObject popup = new GameObject("Floating Score +" + amount);
        popup.transform.position = worldPosition + Vector3.up * 0.35f;
        TextMesh textMesh = popup.AddComponent<TextMesh>();
        textMesh.text = "+" + amount;
        textMesh.anchor = TextAnchor.MiddleCenter;
        textMesh.alignment = TextAlignment.Center;
        textMesh.fontSize = 64;
        textMesh.characterSize = 0.12f;
        textMesh.color = new Color(1f, 0.88f, 0.25f, 1f);
        textMesh.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        MeshRenderer meshRenderer = popup.GetComponent<MeshRenderer>();
        meshRenderer.sortingOrder = 300;
        popup.AddComponent<FloatingScoreText>();
        Destroy(popup, 1.15f);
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