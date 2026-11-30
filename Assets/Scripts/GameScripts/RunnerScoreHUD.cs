using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Screen = UnityEngine.Device.Screen;

public sealed class RunnerScoreHUD : MonoBehaviour
{
    private static readonly Color Background = new Color32(20, 12, 24, 225);
    private static readonly Color Muted = new Color32(232, 204, 225, 255);
    private static readonly Color Gold = new Color32(255, 205, 97, 255);
    private static readonly Color Cyan = new Color32(79, 241, 229, 255);
    private static readonly Color Pink = new Color32(255, 93, 157, 255);

    private ScoreManager score;
    private Canvas canvas;
    private RectTransform panel;
    private TMP_Text points;
    private TMP_Text coins;
    private TMP_Text shield;
    private TMP_Text multiplier;
    private TMP_Text magnet;
    private TMP_Text slow;
    private Vector2Int screenSize;
    private Rect safeArea;
    private int previousPoints = -1, previousCoins = -1;

    private void Awake()
    {
        score = GetComponent<ScoreManager>();
        var root = new GameObject("Marcador de carrera", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(root, gameObject.scene);
        canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1000, 600);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

        panel = Panel(root.transform, "Marcador", Background);
        panel.pivot = new Vector2(0, 1);
        Label(panel, "PUNTOS", new Rect(.07f, .65f, .45f, .23f), 17f, Muted);
        Label(panel, "FICHAS", new Rect(.61f, .65f, .34f, .23f), 17f, Gold);
        points = Label(panel, "0", new Rect(.07f, .21f, .50f, .45f), 31f, Color.white);
        coins = Label(panel, "0", new Rect(.61f, .21f, .33f, .45f), 31f, Color.white);
        shield = Badge("ESCUDO", Cyan);
        multiplier = Badge("X2", Pink);
        magnet = Badge("IMÁN", new Color32(133, 255, 136, 255));
        slow = Badge("FRENO", new Color32(206, 164, 255, 255));
    }

    private TMP_Text Badge(string text, Color color)
    {
        RectTransform badge = Panel(panel, text, Background);
        badge.anchorMin = badge.anchorMax = new Vector2(0, 0);
        badge.pivot = new Vector2(0, 1);
        badge.anchoredPosition = new Vector2(0, -6f);
        badge.sizeDelta = new Vector2(98, 30);
        return Label(badge, text, new Rect(.07f, .05f, .87f, .90f), 16, color);
    }

    private void LateUpdate()
    {
        var game = GameManager.Instance;
        canvas.enabled = game != null && !game.IsPaused && !game.IsGameOver;
        if (!canvas.enabled)
            return;

        var size = new Vector2Int(Screen.width, Screen.height);
        Rect area = Screen.safeArea;
        if (size.x > 0 && size.y > 0 && area.width > 0 && area.height > 0 &&
            (size != screenSize || area != safeArea))
        {
            screenSize = size;
            safeArea = area;
            panel.anchorMin = panel.anchorMax = new Vector2(area.xMin / size.x, area.yMax / size.y);
            panel.anchoredPosition = new Vector2(14, -14);
            panel.sizeDelta = new Vector2(224, 74);
            panel.localScale = Vector3.one * (area.height > area.width ? 1.55f : 1f);
        }

        if (score.Points != previousPoints)
        {
            previousPoints = score.Points;
            points.text = previousPoints.ToString("N0");
        }
        if (score.coins != previousCoins)
        {
            previousCoins = score.coins;
            coins.text = previousCoins.ToString("N0");
        }

        int slot = 0;
        PositionBadge(shield, score.HasShield, ref slot);
        TimedBadge(multiplier, "X2 {0:0}s", score.DoubleScoreRemaining, ref slot);
        TimedBadge(magnet, "IMÁN {0:0}s", score.MagnetRemaining, ref slot);
        TimedBadge(slow, "FRENO {0:0}s", score.SlowRemaining, ref slot);
    }

    private static void TimedBadge(TMP_Text label, string format, float remaining, ref int slot)
    {
        if (remaining > 0f)
            label.SetText(format, Mathf.CeilToInt(remaining));
        PositionBadge(label, remaining > 0f, ref slot);
    }

    private static void PositionBadge(TMP_Text label, bool visible, ref int slot)
    {
        var badge = (RectTransform)label.transform.parent;
        if (badge.gameObject.activeSelf != visible)
            badge.gameObject.SetActive(visible);
        if (!visible)
            return;

        badge.anchoredPosition = new Vector2((slot % 2) * 104f, -6f - (slot / 2) * 35f);
        slot++;
    }

    private void OnDestroy()
    {
        if (canvas != null)
            Destroy(canvas.gameObject);
    }

    public static RectTransform Panel(Transform parent, string name, Color color)
    {
        var rect = (RectTransform)new GameObject(name, typeof(RectTransform), typeof(Image)).transform;
        rect.SetParent(parent, false);
        Image image = rect.GetComponent<Image>();
        image.raycastTarget = false;
        image.color = color;
        return rect;
    }

    public static TMP_Text Label(RectTransform parent, string text, Rect anchors, float size, Color color)
    {
        var label = new GameObject(text, typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        var rect = label.rectTransform;
        rect.SetParent(parent, false);
        rect.anchorMin = anchors.min;
        rect.anchorMax = anchors.max;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        label.text = text;
        label.fontSize = size;
        label.fontStyle = FontStyles.Bold;
        label.horizontalAlignment = HorizontalAlignmentOptions.Left;
        label.verticalAlignment = VerticalAlignmentOptions.Middle;
        label.enableAutoSizing = true;
        label.fontSizeMin = size * .52f;
        label.fontSizeMax = size;
        label.color = color;
        label.raycastTarget = false;
        return label;
    }
}
