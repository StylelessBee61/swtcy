using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField] private List<UIWindow> _uiWindows;
    [SerializeField] private Sprite _settingsButtonSprite;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private IEnumerator Start()
    {
        if (Instance != this)
            yield break;

        GameManager game = GameManager.Instance;
        if (game != null && game.gameObject.scene != gameObject.scene)
        {
            foreach (GameObject root in gameObject.scene.GetRootGameObjects())
            {
                foreach (Camera camera in root.GetComponentsInChildren<Camera>())
                    camera.enabled = false;
                foreach (AudioListener listener in root.GetComponentsInChildren<AudioListener>())
                    listener.enabled = false;
            }
        }

        yield return null;

        foreach (UIWindow window in _uiWindows)
        {
            if (window == null)
                continue;

            Canvas canvas = window.CanvasRectTransform.GetComponent<Canvas>();
            if (canvas != null)
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            window.Hide(true);
        }

        UIWindow menu = FindWindow("MenuUI");
        Connect(menu, "Image (1)", () => OpenFromMenu("CreditsUI"));
        AddSettingsButton(menu);
        UIWindow settings = FindWindow("SettingsUI");
        Connect(settings, "Quit", () => HideWindow("SettingsUI"));
        // The volume artwork was set up as a second button with no action.
        Button volumeArtwork = FindButton(settings, "Volumen");
        if (volumeArtwork != null)
            volumeArtwork.enabled = false;

        UIWindow pause = FindWindow("PauseUI");
        Connect(pause, "Image", () => GameManager.Instance?.Resume());
        Connect(pause, "Image (1)", () => GameManager.Instance?.BackToMenu());

        UIWindow results = FindWindow("GameOverUI");
        Connect(results, "Image", () => GameManager.Instance?.Retry());
        Connect(results, "Image (1)", () => GameManager.Instance?.BackToMenu());

        foreach (UIWindow window in _uiWindows)
        {
            if (window == null)
                continue;

            window.CanvasRectTransform.gameObject.AddComponent<RunnerMenuLayout>()
                .Initialize(window);
            ConfigureRaycasts(window);
        }

        ShowWindow(GameManager.Instance != null && GameManager.Instance.IsPaused
            ? "PauseUI"
            : GameManager.WasGameOver ? "GameOverUI" : "MenuUI");
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private UIWindow FindWindow(string id) => _uiWindows.Find(window => window != null && window.WindowID == id);

    public void ShowWindow(string windowName)
    {
        UIWindow window = FindWindow(windowName);
        if (window == null)
            return;

        window.Show(true);
        EventSystem events = EventSystem.current;
        if (events == null)
            return;

        Selectable first = windowName == "SettingsUI"
            ? window.GetComponentInChildren<Slider>()
            : FindButton(window, "Image") ?? window.GetComponentInChildren<Button>();
        events.SetSelectedGameObject(first != null ? first.gameObject : null);
    }

    public void CloseMenuPanel()
    {
        foreach (string id in new[] { "CreditsUI", "SettingsUI" })
        {
            UIWindow window = FindWindow(id);
            if (window != null && window.CanvasRectTransform.gameObject.activeInHierarchy)
            {
                HideWindow(id);
                return;
            }
        }
    }

    public void HideWindow(string windowName)
    {
        if (windowName == "CreditsUI" || windowName == "SettingsUI")
        {
            FindWindow(windowName)?.Hide(true);
            ShowWindow("MenuUI");
            return;
        }

        FindWindow(windowName)?.Hide();
    }

    private void OpenFromMenu(string windowName)
    {
        FindWindow("MenuUI")?.Hide(true);
        ShowWindow(windowName);
    }

    private static Button FindButton(UIWindow window, string objectName)
    {
        if (window == null)
            return null;

        foreach (Button button in window.GetComponentsInChildren<Button>(true))
            if (button.name == objectName)
                return button;

        return null;
    }

    private static void Connect(UIWindow window, string objectName, UnityEngine.Events.UnityAction action)
    {
        Button button = FindButton(window, objectName);
        if (button != null)
            button.onClick.AddListener(action);
    }

    private static void ConfigureRaycasts(UIWindow window)
    {
        var targets = new HashSet<Graphic>();
        foreach (Selectable control in window.GetComponentsInChildren<Selectable>(true))
        {
            if (!control.enabled)
                continue;

            if (control.targetGraphic != null)
                targets.Add(control.targetGraphic);
            if (control is Slider slider)
                foreach (Graphic graphic in slider.GetComponentsInChildren<Graphic>(true))
                    targets.Add(graphic);
        }

        foreach (Graphic graphic in window.GetComponentsInChildren<Graphic>(true))
            graphic.raycastTarget = targets.Contains(graphic);
    }

    private void AddSettingsButton(UIWindow menu)
    {
        if (menu == null || _settingsButtonSprite == null)
            return;

        var buttonObject = new GameObject("Settings Button", typeof(RectTransform), typeof(Image), typeof(Button));
        var rect = (RectTransform)buttonObject.transform;
        rect.SetParent(menu.CanvasRectTransform, false);
        rect.anchorMin = rect.anchorMax = Vector2.one;
        rect.pivot = Vector2.one;
        rect.sizeDelta = new Vector2(170f, 75f);
        rect.anchoredPosition = new Vector2(-30f, -25f);
        var image = buttonObject.GetComponent<Image>();
        image.sprite = _settingsButtonSprite;
        image.preserveAspect = true;
        var button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(() => OpenFromMenu("SettingsUI"));
    }
}
