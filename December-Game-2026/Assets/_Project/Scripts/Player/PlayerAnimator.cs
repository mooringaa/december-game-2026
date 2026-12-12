using UnityEngine;

/// <summary>
/// Şövalyenin sprite karelerini duruma göre değiştirir: bekleme, yürüme, zıplama (yükselme / düşme).
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class PlayerAnimator : MonoBehaviour
{
    public PlayerController controller;

    [Header("Frames")]
    public Sprite[] idleFrames;
    public Sprite[] walkFrames;
    public Sprite jumpUpFrame;
    public Sprite jumpDownFrame;

    [Header("Speed (frames per second)")]
    public float idleFps = 8f;
    public float walkFps = 12f;

    private enum State { Idle, Walk, Air }

    private SpriteRenderer _sprite;
    private Rigidbody2D _rb;
    private State _state;
    private float _timer;

    private void Awake()
    {
        _sprite = GetComponent<SpriteRenderer>();
        _rb = GetComponent<Rigidbody2D>();
        if (controller == null) controller = GetComponent<PlayerController>();
    }

    private void Update()
    {
        bool grounded = controller != null && controller.IsGrounded();
        bool moving = controller != null && Mathf.Abs(controller.HorizontalInput) > 0.1f;

        State next = !grounded ? State.Air : moving ? State.Walk : State.Idle;
        if (next != _state) { _state = next; _timer = 0f; }
        _timer += Time.deltaTime;

        switch (_state)
        {
            case State.Idle: Play(idleFrames, idleFps); break;
            case State.Walk: Play(walkFrames, walkFps); break;
            case State.Air:
                Sprite s = _rb != null && _rb.velocity.y > 0f ? jumpUpFrame : jumpDownFrame;
                if (s != null) _sprite.sprite = s;
                break;
        }
    }

    private void Play(Sprite[] frames, float fps)
    {
        if (frames == null || frames.Length == 0) return;
        int i = (int)(_timer * fps) % frames.Length;
        _sprite.sprite = frames[i];
    }
}
