using TMPro;
using UnityEngine;

public class CreditsUI : UIWindow
{
    public RectTransform CreateCredits(Transform parent)
    {
        RectTransform panel = RunnerScoreHUD.Panel(parent, "Créditos de Ruta Neón", new Color32(20, 12, 24, 235));
        TMP_Text name = RunnerScoreHUD.Label(panel, "Aslan Yacid Martinez Lazcano",
            new Rect(.07f, .54f, .86f, .30f), 41, Color.white);
        name.horizontalAlignment = HorizontalAlignmentOptions.Center;
        TMP_Text disclosure = RunnerScoreHUD.Label(panel,
            "Se usó inteligencia artificial para crear los assets y desarrollar el juego.",
            new Rect(.07f, .15f, .86f, .35f), 26, new Color32(226, 214, 237, 255));
        disclosure.horizontalAlignment = HorizontalAlignmentOptions.Center;
        disclosure.fontStyle = FontStyles.Normal;
        return panel;
    }
}
