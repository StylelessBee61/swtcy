using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float velocidad = 10f;
    public float velocidadMaxima = 27f;
    public float incrementoVelocidad = 0.55f;
    public float distanciaCarril = 3f;
    public float velocidadCambioCarril = 10f;
    public float fuerzaSalto = 1.75f;
    public float gravedad = -20f;

    private CharacterController controller;
    private RunnerTouchControls touch;
    private float verticalSpeed;
    private float lateralSpeed;
    private int lane = 1;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        touch = gameObject.AddComponent<RunnerTouchControls>();
    }

    private void Update()
    {
        var game = GameManager.Instance;
        touch.Read(game);
        if (game != null && (game.IsGameOver || game.IsPaused) || Time.deltaTime <= 0f)
            return;

        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow) || touch.LaneChange < 0)
            lane = Mathf.Max(0, lane - 1);
        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow) || touch.LaneChange > 0)
            lane = Mathf.Min(2, lane + 1);

        if (controller.isGrounded && verticalSpeed <= 0f)
        {
            verticalSpeed = -2f;
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow) || touch.Jump)
                verticalSpeed = Mathf.Sqrt(fuerzaSalto * -2f * gravedad);
        }

        float step = Time.deltaTime;
        verticalSpeed += gravedad * step;
        velocidad = Mathf.Min(velocidad + incrementoVelocidad * step, velocidadMaxima);
        float x = Mathf.SmoothDamp(transform.position.x, (lane - 1) * distanciaCarril,
            ref lateralSpeed, 1f / velocidadCambioCarril);
        float speedFactor = ScoreManager.Instance != null ? ScoreManager.Instance.ForwardSpeedFactor : 1f;
        controller.Move(new Vector3(x - transform.position.x, verticalSpeed * step, velocidad * speedFactor * step));

        if (transform.position.y < -8f && game != null)
            game.GameOver();
    }
}
