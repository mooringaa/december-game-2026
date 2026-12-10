using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Loot Table", fileName = "NewLootTable")]
public class LootTable : ScriptableObject
{
    [Serializable]
    public class Entry
    {
        public LootItemData item;
        [Range(0f, 1f)] public float chance = 0.5f;
        public int minCount = 1;
        public int maxCount = 1;
    }

    public List<Entry> entries = new List<Entry>();

    /// <summary>Rolls every entry independently and returns what dropped.</summary>
    public void Roll(List<LootItemData> results)
    {
        foreach (var e in entries)
        {
            if (e.item == null || UnityEngine.Random.value > e.chance) continue;
            int count = UnityEngine.Random.Range(e.minCount, e.maxCount + 1);
            for (int i = 0; i < count; i++) results.Add(e.item);
        }
    }
}
