using UnityEngine;
using UnityEngine.InputSystem;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;
using Screen = UnityEngine.Device.Screen;

public sealed class RunnerTouchControls : MonoBehaviour
{
    public int LaneChange { get; private set; }
    public bool Jump { get; private set; }

    private int finger = -1;
    private Vector2 start;
    private bool consumed;
    private bool pauseTouch;
    private GUIStyle pauseStyle;

    public void Read(GameManager game)
    {
        LaneChange = 0;
        Jump = false;
        if (game != null && (game.IsPaused || game.IsGameOver))
        {
            finger = -1;
            return;
        }

        float threshold = Mathf.Clamp(Mathf.Min(Screen.width, Screen.height) * .055f, 25f, 90f);
        Touchscreen touchscreen = Touchscreen.current;
        if (touchscreen == null)
            return;

        foreach (var touch in touchscreen.touches)
        {
            TouchPhase phase = touch.phase.ReadValue();
            int id = touch.touchId.ReadValue();
            Vector2 position = touch.position.ReadValue();
            if (phase == TouchPhase.Began && finger < 0)
            {
                finger = id;
                start = position;
                consumed = false;
                pauseTouch = PauseRect().Contains(start);
            }

            if (id != finger)
                continue;

            bool ended = phase == TouchPhase.Ended;
            if (phase == TouchPhase.Canceled)
                ended = true;
            else if (pauseTouch)
            {
                if (ended && PauseRect().Contains(position))
                    game?.Pause();
            }
            else if (!consumed)
            {
                Vector2 movement = position - start;
                if (movement.sqrMagnitude >= threshold * threshold)
                {
                    if (Mathf.Abs(movement.x) >= Mathf.Abs(movement.y))
                        LaneChange = movement.x < 0 ? -1 : 1;
                    else
                        Jump = movement.y > 0;
                    consumed = true;
                }
                else if (ended)
                {
                    Jump = true;
                }
            }

            if (ended)
                finger = -1;
        }
    }

    private static Rect PauseRect()
    {
        Rect area = Screen.safeArea;
        float size = Mathf.Clamp(Mathf.Min(area.width, area.height) * .12f, 48f, 116f);
        float inset = size * .22f;
        return new Rect(area.xMax - size - inset, area.yMax - size - inset, size, size);
    }

    private void OnGUI()
    {
        GameManager game = GameManager.Instance;
        if (!UnityEngine.Device.Application.isMobilePlatform || game == null || game.IsPaused || game.IsGameOver)
            return;

        Rect rect = PauseRect();
        rect.y = Screen.height - rect.yMax;
        pauseStyle ??= new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleCenter };
        pauseStyle.fontSize = Mathf.RoundToInt(rect.height * .52f);
        GUI.Box(rect, "II", pauseStyle);
    }
}
