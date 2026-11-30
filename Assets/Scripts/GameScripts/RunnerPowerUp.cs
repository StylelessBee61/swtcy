using UnityEngine;

public enum PowerUpKind
{
    Shield,
    DoubleScore,
    Magnet,
    Slow
}

public sealed class RunnerPowerUp : MonoBehaviour
{
    public PowerUpKind Kind { get; set; }
    public Transform Model { get; set; }

    private bool collected;

    private void Update()
    {
        if (Model != null && GameManager.Instance != null && !GameManager.Instance.IsGameOver)
            Model.Rotate(0f, Time.deltaTime * 94f, 0f);
    }

    private void OnTriggerEnter(Collider other)
    {
        var score = ScoreManager.Instance;
        if (collected || !other.CompareTag("Player") || score == null || !score.Activate(Kind, other.transform))
            return;

        collected = true;
        var game = GameManager.Instance;
        if (game != null && game.TryGetComponent(out RunnerTrack track))
            track.PlayPowerUp();
        Destroy(gameObject);
    }
}
