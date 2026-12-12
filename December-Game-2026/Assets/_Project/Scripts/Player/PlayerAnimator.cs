using UnityEngine;

/// <summary>
/// Şövalyenin sprite karelerini duruma göre değiştirir:
/// bekleme, yürüme, zıplama, dash, saldırı ve havada saldırı.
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
    public Sprite[] dashFrames;
    public Sprite[] attackFrames;
    public Sprite[] jumpAttackFrames;

    [Header("Speed (frames per second)")]
    public float idleFps = 8f;
    public float walkFps = 12f;
    public float dashFps = 20f;
    public float attackFps = 18f;

    private enum State { Idle, Walk, Air, Dash }

    private SpriteRenderer _sprite;
    private Rigidbody2D _rb;
    private State _state;
    private float _timer;

    private Sprite[] _attackPlaying;  // null = saldırı oynamıyor
    private float _attackTimer;

    private void Awake()
    {
        _sprite = GetComponent<SpriteRenderer>();
        _rb = GetComponent<Rigidbody2D>();
        if (controller == null) controller = GetComponent<PlayerController>();
    }

    private void OnEnable()
    {
        if (controller != null) controller.Attacked += OnAttacked;
    }

    private void OnDisable()
    {
        if (controller != null) controller.Attacked -= OnAttacked;
    }

    private void OnAttacked()
    {
        bool grounded = controller.IsGrounded();
        _attackPlaying = !grounded && jumpAttackFrames != null && jumpAttackFrames.Length > 0
            ? jumpAttackFrames
            : attackFrames;
        _attackTimer = 0f;
    }

    private void Update()
    {
        // Saldırı animasyonu diğer her şeyin önüne geçer ve bir kez oynar.
        if (_attackPlaying != null && _attackPlaying.Length > 0)
        {
            _attackTimer += Time.deltaTime;
            int i = (int)(_attackTimer * attackFps);
            if (i < _attackPlaying.Length)
            {
                _sprite.sprite = _attackPlaying[i];
                return;
            }
            _attackPlaying = null;
        }

        bool grounded = controller != null && controller.IsGrounded();
        bool moving = controller != null && Mathf.Abs(controller.HorizontalInput) > 0.1f;
        bool dashing = controller != null && controller.IsDashing;

        State next = dashing ? State.Dash : !grounded ? State.Air : moving ? State.Walk : State.Idle;
        if (next != _state) { _state = next; _timer = 0f; }
        _timer += Time.deltaTime;

        switch (_state)
        {
            case State.Idle: Loop(idleFrames, idleFps); break;
            case State.Walk: Loop(walkFrames, walkFps); break;
            case State.Dash: Once(dashFrames, dashFps); break;
            case State.Air:
                Sprite s = _rb != null && _rb.velocity.y > 0f ? jumpUpFrame : jumpDownFrame;
                if (s != null) _sprite.sprite = s;
                break;
        }
    }

    private void Loop(Sprite[] frames, float fps)
    {
        if (frames == null || frames.Length == 0) return;
        _sprite.sprite = frames[(int)(_timer * fps) % frames.Length];
    }

    private void Once(Sprite[] frames, float fps)
    {
        if (frames == null || frames.Length == 0) return;
        _sprite.sprite = frames[Mathf.Min((int)(_timer * fps), frames.Length - 1)];
    }
}
