using TMPro;
using UnityEngine;

public class CreditsUI : UIWindow
{
    public RectTransform CreateCredits(Transform parent)
    {
        RectTransform panel = RunnerScoreHUD.Panel(parent, "Créditos de Ruta Neón", new Color32(20, 12, 24, 235));
        TMP_Text name = RunnerScoreHUD.Label(panel, "Aslan Yacid Martinez Lazcano",
            new Rect(.07f, .20f, .86f, .60f), 41, Color.white);
        name.horizontalAlignment = HorizontalAlignmentOptions.Center;
        return panel;
    }
}
