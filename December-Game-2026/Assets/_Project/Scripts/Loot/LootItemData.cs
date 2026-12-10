using UnityEngine;

[CreateAssetMenu(menuName = "Game/Loot Item", fileName = "NewLootItem")]
public class LootItemData : ScriptableObject
{
    public string displayName = "Loot";
    public LootType type;
    public Sprite icon;

    [Header("Values")]
    [Tooltip("Coins / score / health amount. For Speed and FireRate: bonus multiplier added (0.5 = +50%).")]
    public float amount = 1f;
    [Tooltip("Seconds the effect lasts. Used by Speed, FireRate and Invincibility. 0 = permanent.")]
    public float duration = 5f;

    [Header("Weapon (only for LootType.Weapon)")]
    public WeaponData weapon;
}
