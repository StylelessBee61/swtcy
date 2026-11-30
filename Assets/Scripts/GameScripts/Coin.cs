using UnityEngine;

public class Coin : MonoBehaviour
{
    private const float PullRadius = 6.5f;
    private const float CollectRadius = .65f;
    private bool collected;

    private void Update()
    {
        var game = GameManager.Instance;
        if (collected || (game != null && (game.IsPaused || game.IsGameOver)))
            return;

        var score = ScoreManager.Instance;
        Transform target = score != null ? score.MagnetTarget : null;
        if (target != null)
        {
            Vector3 position = transform.position;
            Vector3 destination = target.position;
            if ((destination - position).sqrMagnitude <= PullRadius * PullRadius)
            {
                Vector3 next = Vector3.MoveTowards(position, destination, 36f * Time.deltaTime);
                if ((destination - next).sqrMagnitude <= CollectRadius * CollectRadius)
                {
                    Collect();
                    return;
                }

                transform.position = next;
            }
        }

        if (game != null)
            transform.Rotate(0, Time.deltaTime * 125f, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            Collect();
    }

    private void Collect()
    {
        var game = GameManager.Instance;
        if (collected || (game != null && (game.IsPaused || game.IsGameOver)))
            return;

        collected = true;
        ScoreManager.Instance?.AddCoin();
        if (game != null && game.TryGetComponent(out RunnerTrack track))
            track.PlayPickup();
        Destroy(gameObject);
    }
}
