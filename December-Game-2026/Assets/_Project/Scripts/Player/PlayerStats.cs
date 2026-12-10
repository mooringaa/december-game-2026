using System;
using UnityEngine;

/// <summary>
/// Player health, coins, score, temporary buffs (speed, fire rate, invincibility)
/// and current weapon. Receives loot via ILootReceiver.
/// </summary>
public class PlayerStats : MonoBehaviour, ILootReceiver
{
    [Header("Health")]
    public int maxHealth = 5;
    public int CurrentHealth { get; private set; }

    [Header("Base values")]
    public float baseMoveSpeed = 5f;
    public WeaponData currentWeapon;

    public int Coins { get; private set; }
    public int Score { get; private set; }

    // Buff timers (seconds left). < 0 means permanent, 0 means inactive.
    private float _speedBonus, _speedTimer;
    private float _fireRateBonus, _fireRateTimer;
    private float _invincibleTimer;

    public float MoveSpeed => baseMoveSpeed * (1f + (_speedTimer != 0f ? _speedBonus : 0f));
    public float FireRateMultiplier => 1f + (_fireRateTimer != 0f ? _fireRateBonus : 0f);
    public bool IsInvincible => _invincibleTimer > 0f;

    public event Action Changed;
    public event Action Died;

    private void Awake()
    {
        CurrentHealth = maxHealth;
    }

    private void Update()
    {
        Tick(ref _speedTimer);
        Tick(ref _fireRateTimer);
        if (_invincibleTimer > 0f) _invincibleTimer = Mathf.Max(0f, _invincibleTimer - Time.deltaTime);
    }

    private static void Tick(ref float timer)
    {
        if (timer > 0f) timer = Mathf.Max(0f, timer - Time.deltaTime);
    }

    public void ApplyLoot(LootItemData item)
    {
        switch (item.type)
        {
            case LootType.Coin:
                Coins += Mathf.RoundToInt(item.amount);
                break;
            case LootType.Score:
                Score += Mathf.RoundToInt(item.amount);
                break;
            case LootType.Health:
                CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + Mathf.RoundToInt(item.amount));
                break;
            case LootType.Speed:
                _speedBonus = item.amount;
                _speedTimer = item.duration > 0f ? item.duration : -1f;
                break;
            case LootType.FireRate:
                _fireRateBonus = item.amount;
                _fireRateTimer = item.duration > 0f ? item.duration : -1f;
                break;
            case LootType.Invincibility:
                _invincibleTimer = item.duration > 0f ? item.duration : 5f;
                break;
            case LootType.Weapon:
                if (item.weapon != null) currentWeapon = item.weapon;
                break;
        }
        Changed?.Invoke();
    }

    public void AddScore(int amount)
    {
        Score += amount;
        Changed?.Invoke();
    }

    public void TakeDamage(int amount)
    {
        if (IsInvincible || CurrentHealth <= 0) return;
        CurrentHealth -= amount;
        Changed?.Invoke();
        if (CurrentHealth <= 0) Died?.Invoke();
    }
}
