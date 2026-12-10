using System;
using System.Collections.Generic;
using System.Linq;

namespace RubysGameStudio.MonsterAtelier
{
    // Pure progression rules shared by the demo and automated release checks.
    public sealed class SurvivorProgress
    {
        public int Level { get; private set; } = 1;
        public float Xp { get; private set; }
        public int PendingLevels { get; private set; }
        public int Rerolls { get; private set; }
        public readonly int[] Stacks = new int[Enum.GetValues(typeof(UpgradeKind)).Length];
        public int RerollsCollected { get; private set; }
        public int RerollsUsed { get; private set; }
        public int OptionCount => 3 + Stacks[(int)UpgradeKind.Options];
        public float SalvosPerSecond => config.salvosPerSecond * (1 + Stacks[(int)UpgradeKind.AttackSpeed] * config.attackSpeedUpgrade);
        readonly SurvivorBalanceConfig config;
        public SurvivorProgress(SurvivorBalanceConfig config) { this.config = config; }
        public float RequiredXp => config.firstLevelXp + config.extraXpPerLevel * (Level - 1);
        public float MaxHealth => config.playerHealth + Stacks[(int)UpgradeKind.Life] * config.lifeUpgrade;
        public float Damage => config.playerDamage * (1 + Stacks[(int)UpgradeKind.Damage] * config.damageUpgrade + Stacks[(int)UpgradeKind.DamageRare] * config.rareDamageUpgrade);
        public float PickupRadius => config.pickupRadius * (1 + Stacks[(int)UpgradeKind.PickupRange] * config.pickupRangeUpgrade + Stacks[(int)UpgradeKind.PickupRangeRare] * config.pickupRangeRareUpgrade);
        public float SpawnMultiplier => 1 + Stacks[(int)UpgradeKind.SpawnRate] * config.spawnRateUpgrade;
        public float Range => config.projectileRange * (1 + Stacks[(int)UpgradeKind.Range] * config.rangeUpgrade);
        public float Speed => config.playerSpeed * (1 + Stacks[(int)UpgradeKind.Speed] * config.speedUpgrade);
        public float Armor => Stacks[(int)UpgradeKind.Armor] * config.armorUpgrade;
        public float Regeneration => Stacks[(int)UpgradeKind.Regeneration] * config.regenerationUpgrade;
        public int ProjectileCount => 1 + Stacks[(int)UpgradeKind.Projectiles];
        public int Pierce => Stacks[(int)UpgradeKind.Pierce];
        public int ExtraTargets => Stacks[(int)UpgradeKind.DoubleTarget];
        public static float Mitigate(float damage, float armor) => damage * 100 / (100 + 10 * armor);
        public void AddXp(float amount)
        {
            Xp += amount * (1 + Stacks[(int)UpgradeKind.Xp] * config.xpUpgrade);
            while (Xp >= RequiredXp) { Xp -= RequiredXp; Level++; PendingLevels++; Rerolls++; RerollsCollected++; }
        }
        public bool Available(UpgradeKind kind, int liveMinions)
        {
            int max = kind switch {
                UpgradeKind.PickupRange => config.maxPickupRangeUpgrades, UpgradeKind.PickupRangeRare => config.maxPickupRangeRareUpgrades,
                UpgradeKind.DamageRare => config.maxRareDamageUpgrades, UpgradeKind.SpawnRate => config.maxSpawnRateUpgrades,
                UpgradeKind.Options => config.maxOptionUpgrades, UpgradeKind.AttackSpeed => config.maxAttackSpeedUpgrades,
                UpgradeKind.Projectiles => config.maxExtraProjectiles, UpgradeKind.Pierce => config.maxPierce,
                UpgradeKind.DoubleTarget => config.maxDoubleTargets, UpgradeKind.Xp => config.maxXpUpgrades,
                UpgradeKind.Range => config.maxRangeUpgrades, UpgradeKind.Speed => config.maxSpeedUpgrades,
                _ => int.MaxValue };
            return kind == UpgradeKind.Minion ? liveMinions < config.maxMinions : Stacks[(int)kind] < max;
        }
        public UpgradeDefinition[] Draw(IEnumerable<UpgradeDefinition> definitions, int liveMinions, Random random)
        {
            var remaining = definitions.Where(d => Available(d.kind, liveMinions)).ToList();
            var result = new List<UpgradeDefinition>();
            for (int i = 0; i < OptionCount && remaining.Count > 0; i++)
            {
                var groups = remaining.GroupBy(d => d.rarity).ToArray();
                float Weight(UpgradeRarity r) => r == UpgradeRarity.Common ? config.commonWeight : r == UpgradeRarity.Rare ? config.rareWeight : config.superRareWeight;
                double roll = random.NextDouble() * groups.Sum(g => Weight(g.Key));
                var group = groups[groups.Length - 1];
                foreach (var g in groups) { roll -= Weight(g.Key); if (roll < 0) { group = g; break; } }
                var options = group.ToArray(); var chosen = options[random.Next(options.Length)];
                result.Add(chosen); remaining.Remove(chosen);
            }
            return result.ToArray();
        }
        public bool Reroll() { if (PendingLevels == 0 || Rerolls == 0) return false; Rerolls--; RerollsUsed++; return true; }
        public bool Select(UpgradeKind kind, int liveMinions)
        {
            if (PendingLevels == 0 || !Available(kind, liveMinions)) return false;
            Stacks[(int)kind]++; PendingLevels--; return true;
        }
    }
}
