using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RubysGameStudio.MonsterAtelier
{
    public enum ProjectileAttackMode { Off, On, Random }
    public enum PickupKind { Regeneration, Speed, Damage, CollectAll }

    public static class SurvivorRules
    {
        public static float RangedProbability(ActorSelection slot) => !slot.ranged ? 0 : slot.rangedMode == ProjectileAttackMode.Random ? .5f : slot.rangedMode == ProjectileAttackMode.Off ? 0 : 1;
        public static float SpawnRate(SurvivorBalanceConfig config, ActorSelection[] slots, float minutes)
        {
            float ranged = slots.Sum(s => s.spawnPercent * .01f * RangedProbability(s));
            return config.initialSpawnRate * (1 + config.spawnIncreasePerMinute * Mathf.Min(minutes, 10) + config.lateSpawnIncreasePerMinute * Mathf.Max(0, minutes - 10)) * (1 - config.rangedSpawnReduction * ranged);
        }
        public static float EnemySpeedMultiplier(float seconds) => 1 + Mathf.Min(10,Mathf.FloorToInt(Mathf.Max(0,seconds)/180))*.1f;
        public static int PickSlot(ActorSelection[] slots, System.Random random)
        {
            int roll = random.Next(slots.Sum(s => s.spawnPercent));
            for (int i = 0; i < slots.Length; i++) { roll -= slots[i].spawnPercent; if (roll < 0) return i; }
            throw new InvalidOperationException("Spawn weights must contain a positive share.");
        }
        public static void SetShare(ActorSelection[] slots, int selected, int percent)
        {
            percent = Mathf.Clamp(percent, 0, 100);
            int rest = 100 - percent, total = slots.Where((s, i) => i != selected).Sum(s => s.spawnPercent);
            var remainders = new List<(int index, float fraction)>();
            int assigned = 0;
            for (int i = 0; i < slots.Length; i++) if (i != selected)
            {
                float exact = total == 0 ? rest / (float)(slots.Length - 1) : rest * slots[i].spawnPercent / (float)total;
                slots[i].spawnPercent = Mathf.FloorToInt(exact); assigned += slots[i].spawnPercent;
                remainders.Add((i, exact - slots[i].spawnPercent));
            }
            foreach (var item in remainders.OrderByDescending(r => r.fraction).ThenBy(r => r.index).Take(rest - assigned)) slots[item.index].spawnPercent++;
            slots[selected].spawnPercent = percent;
        }
    }

    [Serializable]
    public sealed class SurvivorRunRecord
    {
        public string characterId, characterName;
        public int score, level, kills, shots, projectileHits, rerollsCollected, rerollsUsed, pickups;
        public int healthPickups, speedPickups, damagePickups, collectAllPickups;
        public float seconds;
        public string runId, endedAt, endReason, arena, aiming;
    }
    public static class SurvivorHistory
    {
        const string Key = "RubySurvivorHistoryV1";
        [Serializable] sealed class Records { public List<SurvivorRunRecord> runs = new List<SurvivorRunRecord>(); public SurvivorRunRecord best; }
        static bool Better(SurvivorRunRecord a,SurvivorRunRecord b) => b==null||a.score>b.score||a.score==b.score&&(a.level>b.level||a.level==b.level&&a.seconds>b.seconds);
        static Records Load()
        {
            Records data;
            try { data=JsonUtility.FromJson<Records>(PlayerPrefs.GetString(Key,"{}"))??new Records(); }
            catch(ArgumentException) {data=new Records();}
            data.runs=(data.runs??new List<SurvivorRunRecord>()).Where(r=>r!=null).Take(5).ToList();
            foreach(var record in data.runs)if(Better(record,data.best))data.best=record;
            return data;
        }
        public static List<SurvivorRunRecord> Read() => Load().runs;
        public static SurvivorRunRecord Best() => Load().best;
        public static void Add(SurvivorRunRecord record)
        {
            var data=Load();
            if(!string.IsNullOrEmpty(record.runId)&&data.runs.Any(r=>r.runId==record.runId))return;
            data.runs.Insert(0,record);data.runs=data.runs.Take(5).ToList();
            if(Better(record,data.best))data.best=record;
            PlayerPrefs.SetString(Key,JsonUtility.ToJson(data));PlayerPrefs.Save();
        }
    }
}
