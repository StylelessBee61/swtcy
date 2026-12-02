using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public static bool WasGameOver { get; private set; }
    public static string CurrentUIMode { get; private set; } = "Menu";
    public static int LastScore { get; private set; }
    public static int LastCoins { get; private set; }
    public static int BestScore => PlayerPrefs.GetInt("Runner.Best");

    public bool IsGameOver { get; private set; }
    public bool IsPaused { get; private set; }

    [SerializeField] private string gameSceneName = "Game";
    [SerializeField] private string uiSceneName = "UI";

    private AsyncOperation unloadingOverlay;
    private bool loading;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Time.timeScale = 1f;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void InitializeAudio()
    {
        AudioListener.volume = PlayerPrefs.GetFloat("Runner.Volume", 0.7f);

        var audioRoot = new GameObject("Audio de Ruta Neón", typeof(AudioListener));
        DontDestroyOnLoad(audioRoot);

        AudioClip soundtrack = Resources.Load<AudioClip>("RutaNeon/Musica");
        if (soundtrack == null)
        {
            Debug.LogWarning("No se encontró la música de Ruta Neón.");
            return;
        }

        AudioSource music = audioRoot.AddComponent<AudioSource>();
        music.clip = soundtrack;
        music.loop = true;
        music.spatialBlend = 0f;
        music.volume = .4f;
        music.Play();
    }

    private void Start()
    {
        if (gameObject.scene.name == gameSceneName)
            gameObject.AddComponent<RunnerTrack>();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void StartGame() => Retry();

    public void Pause()
    {
        if (loading || IsGameOver || IsPaused || gameObject.scene.name != gameSceneName
            || (unloadingOverlay != null && !unloadingOverlay.isDone))
            return;

        IsPaused = true;
        CurrentUIMode = "Pause";
        Time.timeScale = 0f;
        SceneManager.LoadScene(uiSceneName, LoadSceneMode.Additive);
    }

    public void Resume()
    {
        if (loading || !IsPaused || !SceneManager.GetSceneByName(uiSceneName).isLoaded
            || (unloadingOverlay != null && !unloadingOverlay.isDone))
            return;

        unloadingOverlay = SceneManager.UnloadSceneAsync(uiSceneName);
        unloadingOverlay.completed += _ =>
        {
            if (this == null || loading)
                return;

            IsPaused = false;
            CurrentUIMode = "Game";
            Time.timeScale = 1f;
        };
    }

    public void GameOver()
    {
        if (loading || IsGameOver)
            return;

        IsGameOver = true;
        WasGameOver = true;
        CurrentUIMode = "GameOver";
        var score = ScoreManager.Instance;
        score?.StopScore();
        LastScore = score == null ? 0 : score.Points;
        LastCoins = score == null ? 0 : score.coins;
        if (LastScore > BestScore)
        {
            PlayerPrefs.SetInt("Runner.Best", LastScore);
            PlayerPrefs.Save();
        }

        IsPaused = false;
        RunnerTrack track = GetComponent<RunnerTrack>();
        if (track != null)
            track.PlayCrash();
        SceneManager.LoadScene(uiSceneName, LoadSceneMode.Additive);
    }

    public void Retry()
    {
        WasGameOver = false;
        CurrentUIMode = "Game";
        Load(gameSceneName);
    }

    public void BackToMenu()
    {
        WasGameOver = false;
        CurrentUIMode = "Menu";
        Load(uiSceneName);
    }

    private void Load(string scene)
    {
        if (loading)
            return;

        loading = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(scene);
    }

    public void QuitGame() => Application.Quit();

    public void TogglePause()
    {
        if (IsPaused)
            Resume();
        else
            Pause();
    }

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape))
            return;

        if (gameObject.scene.name == uiSceneName)
            UIManager.Instance?.CloseMenuPanel();
        else
            TogglePause();
    }
}
