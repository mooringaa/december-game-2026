using UnityEngine;

namespace RubysGameStudio.MonsterAtelier
{
    public enum UpgradeKind { Life, Damage, Regeneration, Armor, Projectiles, Pierce, Xp, Range, DoubleTarget, Minion, Speed, Options, AttackSpeed, PickupRange, PickupRangeRare, DamageRare, SpawnRate }
    public enum UpgradeRarity { Common, Rare, SuperRare }
    [CreateAssetMenu(menuName = "Ruby's Game Studio/Upgrade")]
    public sealed class UpgradeDefinition : ScriptableObject
    {
        public UpgradeKind kind;
        public UpgradeRarity rarity;
        public string title;
        [TextArea] public string description;
        public Sprite icon;
    }
}
