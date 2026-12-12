using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public VirtualJoystick joystick;
    public float moveSpeed = 5f;
    public float jumpForce = 12f;

    [Header("Dash")]
    public float dashSpeed = 16f;
    public float dashDuration = 0.15f;
    public float dashCooldown = 0.6f;

    [Header("Attack")]
    public int attackDamage = 1;
    public float attackRange = 1.2f;
    public Vector2 attackOffset = new Vector2(0.9f, -0.4f);
    public float attackCooldown = 0.4f;

    private Rigidbody2D _rb;
    private BoxCollider2D _col;
    private SpriteRenderer _sprite;

    private float _inputX;
    private bool _jumpQueued;
    private int _facing = 1;

    private float _dashTimer;
    private float _dashCooldownTimer;
    private float _attackCooldownTimer;

    public bool IsDashing => _dashTimer > 0f;
    public event Action Attacked;
    public float HorizontalInput => _inputX;

    private readonly HashSet<Enemy> _hitBuffer = new HashSet<Enemy>();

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

        // Klavye kısayolları (editörde denemek için)
        if (Input.GetButtonDown("Jump")) Jump();
        if (Input.GetKeyDown(KeyCode.LeftShift)) Dash();
        if (Input.GetKeyDown(KeyCode.J)) Attack();

        if (_inputX > 0.05f) _facing = 1;
        else if (_inputX < -0.05f) _facing = -1;
        _sprite.flipX = _facing < 0;

        if (_dashCooldownTimer > 0f) _dashCooldownTimer -= Time.deltaTime;
        if (_attackCooldownTimer > 0f) _attackCooldownTimer -= Time.deltaTime;
    }

    private void FixedUpdate()
    {
        if (_dashTimer > 0f)
        {
            _dashTimer -= Time.fixedDeltaTime;
            _rb.velocity = new Vector2(_facing * dashSpeed, 0f);
            _jumpQueued = false;
            return;
        }

        _rb.velocity = new Vector2(_inputX * moveSpeed, _rb.velocity.y);

        if (_jumpQueued && IsGrounded())
            _rb.velocity = new Vector2(_rb.velocity.x, jumpForce);

        _jumpQueued = false;
    }

    // --- Butonların çağırdığı fonksiyonlar ---

    public void Jump()
    {
        _jumpQueued = true;
    }

    public void Dash()
    {
        if (_dashTimer > 0f || _dashCooldownTimer > 0f) return;
        _dashTimer = dashDuration;
        _dashCooldownTimer = dashCooldown;
    }

    public void Attack()
    {
        if (_attackCooldownTimer > 0f) return;
        _attackCooldownTimer = attackCooldown;
        Attacked?.Invoke();

        _hitBuffer.Clear();
        foreach (var hit in Physics2D.OverlapCircleAll(AttackCenter(), attackRange))
        {
            var enemy = hit.GetComponentInParent<Enemy>();
            if (enemy != null) _hitBuffer.Add(enemy);
        }
        foreach (var enemy in _hitBuffer) enemy.TakeDamage(attackDamage);
    }

    // ------------------------------------------

    private Vector2 AttackCenter()
    {
        return (Vector2)transform.position + new Vector2(attackOffset.x * _facing, attackOffset.y);
    }

    public bool IsGrounded()
    {
        Bounds b = _col.bounds;
        Vector2 center = new Vector2(b.center.x, b.min.y - 0.05f);
        Vector2 size = new Vector2(b.size.x * 0.9f, 0.1f);

        foreach (var hit in Physics2D.OverlapBoxAll(center, size, 0f))
            if (hit != _col && !hit.isTrigger) return true;

        return false;
    }

    private void OnDrawGizmosSelected()
    {
        int dir = Application.isPlaying ? _facing : 1;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere((Vector2)transform.position + new Vector2(attackOffset.x * dir, attackOffset.y), attackRange);
    }
}
