using UnityEngine;

public class GameOverUI : UIWindow
{
    public RectTransform CreateSummary(Transform parent)
    {
        RectTransform summary = RunnerScoreHUD.Panel(parent, "Resultado de carrera", new Color32(20, 12, 24, 235));
        var title = RunnerScoreHUD.Label(summary, "PUNTOS", new Rect(.11f, .70f, .78f, .25f),
            28, new Color32(246, 168, 206, 255));
        var points = RunnerScoreHUD.Label(summary, GameManager.LastScore.ToString("N0"),
            new Rect(.07f, .32f, .86f, .38f), 58, Color.white);
        var details = RunnerScoreHUD.Label(summary,
            $"Récord {GameManager.BestScore:N0}   ·   Fichas {GameManager.LastCoins:N0}",
            new Rect(.05f, .06f, .90f, .25f), 25, new Color32(255, 215, 143, 255));
        title.horizontalAlignment = points.horizontalAlignment = details.horizontalAlignment = TMPro.HorizontalAlignmentOptions.Center;
        return summary;
    }
}
