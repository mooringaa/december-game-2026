using UnityEngine;

/// <summary>
/// Basic enemy: health, damage intake and loot drop on death.
/// Movement/AI goes into separate scripts.
/// </summary>
public class Enemy : MonoBehaviour
{
    public EnemyData data;
    public LootPickup lootPickupPrefab;

    public int CurrentHealth { get; private set; }
    public bool IsDead { get; private set; }

    private void Start()
    {
        CurrentHealth = data != null ? data.maxHealth : 1;
    }

    public void TakeDamage(int amount)
    {
        if (IsDead) return;
        CurrentHealth -= amount;
        if (CurrentHealth <= 0) Die();
    }

    private void Die()
    {
        IsDead = true;

        if (data != null)
        {
            LootDropper.Drop(data.lootTable, lootPickupPrefab, transform.position);

            var player = FindObjectOfType<PlayerStats>();
            if (player != null) player.AddScore(data.scoreValue);
        }

        Destroy(gameObject);
    }
}
