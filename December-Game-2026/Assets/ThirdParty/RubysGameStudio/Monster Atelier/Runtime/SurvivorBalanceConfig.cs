using UnityEngine;

namespace RubysGameStudio.MonsterAtelier
{
    [CreateAssetMenu(menuName = "Ruby's Game Studio/Survivor Balance")]
    public sealed class SurvivorBalanceConfig : ScriptableObject
    {
        public Vector2 arenaSize = new Vector2(40, 40);
        public float cameraOrthographicSize = 12;
        public float playerHealth = 100, playerDamage = 10, playerSpeed = 4, salvosPerSecond = 2;
        public float projectileSpeed = 10, projectileRange = 6, projectileSpacing = .3f;
        public float enemyHealth = 30, enemyDamage = 5, enemySpeed = 1.5f, enemyShotInterval = 2, enemyRange = 6;
        public float initialSpawnRate = 1, spawnIncreasePerMinute = .1f, healthIncreasePerMinute = .25f, damageIncreasePerMinute = .1f;
        public float xpPerEnemy = 10, pickupRadius = 1.5f, firstLevelXp = 30, extraXpPerLevel = 15;
        public float invulnerability = .5f, lifeUpgrade = 20, damageUpgrade = .2f, regenerationUpgrade = 1, armorUpgrade = 1;
        public float xpUpgrade = .1f, rangeUpgrade = .1f, speedUpgrade = .1f;
        public float commonWeight = 89, rareWeight = 9, superRareWeight = 2;
        public float lateSpawnIncreasePerMinute = .02f, rangedSpawnReduction = .4f, enemyProjectileDamageMultiplier = .5f;
        public float enemyInvulnerability = .1f, attackSpeedUpgrade = .2f;
        public float pickupChance = .1f, pickupDuration = 15, pickupLifetime = 60, potionHealing = .3f, temporaryBoost = .25f;
        public float rangedSpawnWait = 1.6f, pickupRangeUpgrade = .25f, pickupRangeRareUpgrade = .5f, rareDamageUpgrade = .4f, spawnRateUpgrade = .1f;
        public int maxPickupRangeUpgrades = 4, maxPickupRangeRareUpgrades = 2, maxRareDamageUpgrades = 4, maxSpawnRateUpgrades = 5;
        public int maxOptionUpgrades = 2, maxAttackSpeedUpgrades = 4;
        public int maxMinions = 3, maxExtraProjectiles = 5, maxPierce = 5, maxDoubleTargets = 2, maxXpUpgrades = 10, maxRangeUpgrades = 10, maxSpeedUpgrades = 3;
    }
}
