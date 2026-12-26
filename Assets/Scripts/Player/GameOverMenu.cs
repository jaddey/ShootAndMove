using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverMenu : MonoBehaviour
{
    private static GameOverMenu _instance;

    public static void Show()
    {
        if (_instance == null)
        {
            GameObject menuObject = new GameObject("GameOverMenu");
            _instance = menuObject.AddComponent<GameOverMenu>();
        }

        _instance.BuildMenu();
        Time.timeScale = 0f;
    }

    private void BuildMenu()
    {
        if (GetComponentInChildren<Canvas>() != null)
            return;

        EnsureEventSystem();

        GameObject canvasObject = new GameObject("GameOverCanvas");
        canvasObject.transform.SetParent(transform, false);

        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;
        canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObject.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1920f, 1080f);
        canvasObject.AddComponent<GraphicRaycaster>();

        GameObject overlay = CreateUIObject("Overlay", canvasObject.transform);
        Image overlayImage = overlay.AddComponent<Image>();
        overlayImage.color = new Color(0f, 0f, 0f, 0.78f);
        SetStretch(overlay.GetComponent<RectTransform>());

        GameObject titleObject = CreateUIObject("GameOverTitle", overlay.transform);
        Text title = titleObject.AddComponent<Text>();
        title.font = GetBuiltinFont();
        title.text = "GAME OVER";
        title.fontSize = 56;
        title.fontStyle = FontStyle.Bold;
        title.alignment = TextAnchor.MiddleCenter;
        title.color = Color.white;
        RectTransform titleRect = title.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.2f, 0.55f);
        titleRect.anchorMax = new Vector2(0.8f, 0.72f);
        titleRect.offsetMin = Vector2.zero;
        titleRect.offsetMax = Vector2.zero;

        GameObject buttonObject = CreateUIObject("RestartButton", overlay.transform);
        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.35f, 0.38f);
        buttonRect.anchorMax = new Vector2(0.65f, 0.49f);
        buttonRect.offsetMin = Vector2.zero;
        buttonRect.offsetMax = Vector2.zero;

        Image buttonImage = buttonObject.AddComponent<Image>();
        buttonImage.color = new Color(0.15f, 0.55f, 0.3f, 1f);

        Button button = buttonObject.AddComponent<Button>();
        button.targetGraphic = buttonImage;
        button.onClick.AddListener(RestartLevel);

        GameObject buttonLabelObject = CreateUIObject("Label", buttonObject.transform);
        Text buttonLabel = buttonLabelObject.AddComponent<Text>();
        buttonLabel.font = GetBuiltinFont();
        buttonLabel.text = "RESTART LEVEL";
        buttonLabel.fontSize = 28;
        buttonLabel.fontStyle = FontStyle.Bold;
        buttonLabel.alignment = TextAnchor.MiddleCenter;
        buttonLabel.color = Color.white;
        SetStretch(buttonLabel.GetComponent<RectTransform>());
    }

    private static Font GetBuiltinFont()
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null)
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");

        if (font == null)
            Debug.LogError("GameOverMenu could not load a built-in UI font.");

        return font;
    }

    private static GameObject CreateUIObject(string objectName, Transform parent)
    {
        GameObject uiObject = new GameObject(objectName, typeof(RectTransform));
        uiObject.transform.SetParent(parent, false);
        return uiObject;
    }

    private static void SetStretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void EnsureEventSystem()
    {
        if (FindObjectOfType<EventSystem>() != null)
            return;

        GameObject eventSystemObject = new GameObject("EventSystem");
        eventSystemObject.AddComponent<EventSystem>();
        eventSystemObject.AddComponent<StandaloneInputModule>();
    }

    private void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnDestroy()
    {
        if (_instance == this)
            _instance = null;
    }
}
