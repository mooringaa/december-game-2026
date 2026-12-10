using UnityEngine;

[CreateAssetMenu(menuName = "Game/Enemy Data", fileName = "NewEnemy")]
public class EnemyData : ScriptableObject
{
    public string displayName = "Enemy";
    public int maxHealth = 3;
    public int contactDamage = 1;
    public float moveSpeed = 2f;
    public int scoreValue = 10;
    public LootTable lootTable;
}
