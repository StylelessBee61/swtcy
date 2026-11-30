using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [Header("UI")]
    public TMP_Text scoreText;
    public TMP_Text coinText;

    [Header("Puntuación")]
    public float puntosPorSegundo = 10f;
    [SerializeField] private int pointsPerCoin = 25;

    public int coins { get; private set; }
    public float score { get; private set; }
    public int Points => Mathf.FloorToInt(score);
    public bool HasShield { get; private set; }
    public float DoubleScoreRemaining { get; private set; }
    public float MagnetRemaining { get; private set; }
    public float SlowRemaining { get; private set; }
    public Transform MagnetTarget => MagnetRemaining > 0f && IsRunning() ? magnetTarget : null;
    public float ForwardSpeedFactor => SlowRemaining > 0f ? .68f : 1f;

    private Transform magnetTarget;

    private bool detenido;
    private float protectedAfterHit;
    private int Multiplier => DoubleScoreRemaining > 0f ? 2 : 1;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start() => gameObject.AddComponent<RunnerScoreHUD>();

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void Update()
    {
        if (!IsRunning())
            return;

        float elapsed = Time.deltaTime;
        score += puntosPorSegundo * (elapsed + Mathf.Min(elapsed, DoubleScoreRemaining));
        DoubleScoreRemaining = Mathf.Max(0f, DoubleScoreRemaining - elapsed);
        MagnetRemaining = Mathf.Max(0f, MagnetRemaining - elapsed);
        SlowRemaining = Mathf.Max(0f, SlowRemaining - elapsed);
        protectedAfterHit = Mathf.Max(0f, protectedAfterHit - elapsed);
        UpdateUI();
    }

    public void AddCoin()
    {
        if (!IsRunning())
            return;

        coins++;
        score += pointsPerCoin * Multiplier;
        UpdateUI();
    }

    public bool Activate(PowerUpKind kind, Transform player)
    {
        if (!IsRunning())
            return false;

        switch (kind)
        {
            case PowerUpKind.Shield:
                if (HasShield)
                    return false;
                HasShield = true;
                break;
            case PowerUpKind.DoubleScore:
                DoubleScoreRemaining = 10f;
                break;
            case PowerUpKind.Magnet:
                magnetTarget = player;
                MagnetRemaining = 8f;
                break;
            case PowerUpKind.Slow:
                SlowRemaining = 7f;
                break;
        }
        return true;
    }

    public bool AbsorbCollision()
    {
        if (!IsRunning())
            return false;
        if (protectedAfterHit > 0f)
            return true;
        if (!HasShield)
            return false;

        HasShield = false;
        protectedAfterHit = .35f;
        return true;
    }

    public void StopScore() => detenido = true;

    public void ResetScore()
    {
        score = 0f;
        coins = 0;
        HasShield = false;
        DoubleScoreRemaining = 0f;
        MagnetRemaining = 0f;
        SlowRemaining = 0f;
        magnetTarget = null;
        protectedAfterHit = 0f;
        detenido = false;
        UpdateUI();
    }

    private bool IsRunning()
    {
        var game = GameManager.Instance;
        return !detenido && (game == null || (!game.IsGameOver && !game.IsPaused));
    }

    private void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "Puntos: " + Points;
        if (coinText != null)
            coinText.text = "Fichas: " + coins;
    }
}
