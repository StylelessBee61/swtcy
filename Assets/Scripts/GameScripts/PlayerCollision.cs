using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (!hit.collider.CompareTag("Obstacle"))
            return;

        var game = GameManager.Instance;
        if (game == null || game.IsGameOver || game.IsPaused)
            return;

        if (ScoreManager.Instance != null && ScoreManager.Instance.AbsorbCollision())
        {
            hit.collider.gameObject.SetActive(false);
            if (game.TryGetComponent(out RunnerTrack track))
                track.PlayShieldHit();
            return;
        }

        game.GameOver();
    }
}
