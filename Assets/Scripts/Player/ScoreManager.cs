using UnityEngine;
using UnityEngine.UI;

/// <summary>Tracks the run score and creates a small screen-space score display.</summary>
[DisallowMultipleComponent]
public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [SerializeField] private int _startingScore;
    private int _score;
    private Text _scoreText;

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
        if (amount <= 0) return;
        _score += amount;
        RefreshDisplay();
    }

    private void CreateScoreDisplay()
    {
        GameObject canvasObject = new GameObject("Score HUD");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        canvasObject.AddComponent<GraphicRaycaster>();

        GameObject label = new GameObject("Score", typeof(RectTransform), typeof(Text), typeof(Outline));
        label.transform.SetParent(canvasObject.transform, false);
        RectTransform rect = label.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(1f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(1f, 1f);
        rect.anchoredPosition = new Vector2(-28f, -24f);
        rect.sizeDelta = new Vector2(300f, 64f);

        _scoreText = label.GetComponent<Text>();
        _scoreText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        _scoreText.fontSize = 34;
        _scoreText.fontStyle = FontStyle.Bold;
        _scoreText.alignment = TextAnchor.UpperRight;
        _scoreText.color = new Color(1f, 0.88f, 0.32f, 1f);
        _scoreText.horizontalOverflow = HorizontalWrapMode.Overflow;
        _scoreText.verticalOverflow = VerticalWrapMode.Overflow;
        Outline outline = label.GetComponent<Outline>();
        outline.effectColor = new Color(0.08f, 0.06f, 0.02f, 0.95f);
        outline.effectDistance = new Vector2(2f, -2f);
    }

    private void RefreshDisplay()
    {
        if (_scoreText != null)
            _scoreText.text = $"SCORE  {_score:N0}";
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}