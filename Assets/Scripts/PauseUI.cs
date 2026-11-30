public class PauseUI : UIWindow
{
    public void PauseGame() => GameManager.Instance?.Pause();
    public void ResumeGame() => GameManager.Instance?.Resume();
    public void BackToMenu() => GameManager.Instance?.BackToMenu();
}
