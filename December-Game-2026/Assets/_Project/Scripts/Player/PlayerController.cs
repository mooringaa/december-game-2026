using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public VirtualJoystick joystick;
    
    public float moveSpeed = 5f;
    public float jumpForce = 12f;

    private Rigidbody2D _rb;
    private BoxCollider2D _col;
    private SpriteRenderer _sprite;
    private float _inputX;
    private bool _jumpQueued;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _col = GetComponent<BoxCollider2D>();
        _sprite = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        if (joystick != null && Mathf.Abs(joystick.Value.x) > 0.1f) 
            x = joystick.Value.x;
        _inputX = x;
        if (Input.GetButtonDown("Jump")) _jumpQueued = true;

        if (_inputX > 0) _sprite.flipX = false;
        else if (_inputX < 0) _sprite.flipX = true;
    }

    private void FixedUpdate()
    {
        _rb.velocity = new Vector2(_inputX * moveSpeed, _rb.velocity.y);

        if (_jumpQueued && IsGrounded())
            _rb.velocity = new Vector2(_rb.velocity.x, jumpForce);

        _jumpQueued = false;
    }

    private bool IsGrounded()
    {
        Bounds b = _col.bounds;
        Vector2 center = new Vector2(b.center.x, b.min.y - 0.05f);
        Vector2 size = new Vector2(b.size.x * 0.9f, 0.1f);

        foreach (var hit in Physics2D.OverlapBoxAll(center, size, 0f))
            if (hit != _col && !hit.isTrigger) return true;

        return false;
    }
}