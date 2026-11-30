using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Screen = UnityEngine.Device.Screen;

public sealed class RunnerMenuLayout : MonoBehaviour
{
    private readonly List<Placement> placements = new();
    private RectTransform safeRoot;
    private Canvas canvas;
    private Rect previousSafeArea;
    private Vector2Int previousScreen;
    private Vector2 previousCanvasSize;

    private struct Placement
    {
        public RectTransform Control;
        public Vector2 Wide;
        public Vector2 Tall;
        public float WideWidth;
        public float TallWidth;
        public float Ratio;
        public bool MinimumTouchHeight;
    }

    public void Initialize(UIWindow window)
    {
        canvas = GetComponent<Canvas>();
        safeRoot = new GameObject("Área segura", typeof(RectTransform)).GetComponent<RectTransform>();
        safeRoot.SetParent(transform, false);
        foreach (Image image in GetComponentsInChildren<Image>(true))
        {
            if (image.sprite == null || !image.sprite.name.StartsWith("Background Image"))
                continue;

            image.rectTransform.pivot = new Vector2(.5f, .5f);
            image.rectTransform.anchoredPosition = Vector2.zero;
            var fitter = image.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fitter.aspectRatio = image.sprite.rect.width / image.sprite.rect.height;
        }

        switch (window.WindowID)
        {
            case "MenuUI":
                PlaceButton(window, "Image", new Vector2(.23f, .15f), new Vector2(.5f, .30f));
                PlaceButton(window, "Image (1)", new Vector2(.77f, .15f), new Vector2(.5f, .19f));
                PlaceButton(window, "Settings Button", new Vector2(.88f, .86f), new Vector2(.5f, .08f), .10f, .27f);
                break;
            case "PauseUI":
                PlaceButton(window, "Image", new Vector2(.5f, .55f), new Vector2(.5f, .52f));
                PlaceButton(window, "Image (1)", new Vector2(.5f, .31f), new Vector2(.5f, .37f));
                break;
            case "GameOverUI":
                PlaceButton(window, "Image", new Vector2(.24f, .16f), new Vector2(.5f, .29f));
                PlaceButton(window, "Image (1)", new Vector2(.76f, .16f), new Vector2(.5f, .16f));
                if (window is GameOverUI results)
                    Place(results.CreateSummary(safeRoot), new Vector2(.5f, .39f), new Vector2(.5f, .49f),
                        .32f, .83f, 2.45f);
                break;
            case "CreditsUI":
                PlaceButton(window, "Image", new Vector2(.5f, .16f), new Vector2(.5f, .13f));
                if (window is CreditsUI credits)
                    Place(credits.CreateCredits(safeRoot), new Vector2(.5f, .56f), new Vector2(.5f, .57f),
                        .48f, .87f, 3.15f);
                break;
            case "SettingsUI":
                PlaceButton(window, "Quit", new Vector2(.5f, .23f), new Vector2(.5f, .27f));
                Slider slider = window.GetComponentInChildren<Slider>(true);
                if (slider != null)
                    Place((RectTransform)slider.transform, new Vector2(.54f, .50f), new Vector2(.55f, .49f),
                        .25f, .55f, 6f, true);
                foreach (Image image in window.GetComponentsInChildren<Image>(true))
                    if (image.name == "Volumen")
                        Place(image.rectTransform, new Vector2(.36f, .50f), new Vector2(.21f, .49f),
                            .07f, .10f, 1f);
                break;
        }
    }

    private void OnEnable() => Refresh();
    private void LateUpdate() => Refresh();

    private void Refresh()
    {
        if (safeRoot == null)
            return;

        var screen = new Vector2Int(Screen.width, Screen.height);
        Rect area = Screen.safeArea;
        Vector2 canvasSize = ((RectTransform)transform).rect.size;
        if (screen == previousScreen && area == previousSafeArea && canvasSize == previousCanvasSize)
            return;

        previousScreen = screen;
        previousSafeArea = area;
        previousCanvasSize = canvasSize;
        Fit(area, screen);
    }

    private void Fit(Rect area, Vector2Int screen)
    {
        if (screen.x <= 0 || screen.y <= 0 || area.width <= 0 || area.height <= 0)
            return;

        var size = new Vector2(screen.x, screen.y);
        safeRoot.anchorMin = area.min / size;
        safeRoot.anchorMax = area.max / size;
        safeRoot.offsetMin = safeRoot.offsetMax = Vector2.zero;

        bool portrait = area.height > area.width;
        float canvasScale = Mathf.Max(.01f, canvas.scaleFactor);
        float width = area.width / canvasScale;
        float height = area.height / canvasScale;
        foreach (Placement placement in placements)
        {
            Vector2 anchor = portrait ? placement.Tall : placement.Wide;
            float controlWidth = width * (portrait ? placement.TallWidth : placement.WideWidth);
            float controlHeight = controlWidth / placement.Ratio;
            if (placement.MinimumTouchHeight)
                controlHeight = Mathf.Max(48f / canvasScale, controlHeight);

            controlHeight = Mathf.Min(controlHeight, height * (portrait && placement.MinimumTouchHeight ? .095f : .19f));
            controlWidth = placement.Ratio > 4f ? controlWidth
                : Mathf.Min(width * .9f, controlHeight * placement.Ratio);
            placement.Control.anchorMin = placement.Control.anchorMax = anchor;
            placement.Control.anchoredPosition = Vector2.zero;
            placement.Control.sizeDelta = new Vector2(controlWidth, controlHeight);
        }
    }

    private void PlaceButton(UIWindow window, string name, Vector2 wide, Vector2 tall,
        float wideWidth = .19f, float tallWidth = .55f)
    {
        foreach (Button button in window.GetComponentsInChildren<Button>(true))
        {
            if (button.name != name || !button.enabled)
                continue;

            float ratio = 2.25f;
            if (button.targetGraphic is Image image && image.sprite != null)
            {
                image.preserveAspect = true;
                ratio = image.sprite.rect.width / image.sprite.rect.height;
            }

            Place((RectTransform)button.transform, wide, tall, wideWidth, tallWidth, ratio, true);
            return;
        }
    }

    private void Place(RectTransform control, Vector2 wide, Vector2 tall,
        float wideWidth, float tallWidth, float ratio, bool minimumTouchHeight = false)
    {
        control.SetParent(safeRoot, false);
        control.pivot = new Vector2(.5f, .5f);
        control.localScale = Vector3.one;
        control.localRotation = Quaternion.identity;
        placements.Add(new Placement
        {
            Control = control,
            Wide = wide,
            Tall = tall,
            WideWidth = wideWidth,
            TallWidth = tallWidth,
            Ratio = ratio,
            MinimumTouchHeight = minimumTouchHeight
        });
    }
}
