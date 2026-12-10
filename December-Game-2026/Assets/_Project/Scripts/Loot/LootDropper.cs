using System.Collections.Generic;
using UnityEngine;

/// <summary>Spawns the pickups for a loot table roll.</summary>
public static class LootDropper
{
    private static readonly List<LootItemData> Buffer = new List<LootItemData>();

    public static void Drop(LootTable table, LootPickup pickupPrefab, Vector3 position)
    {
        if (table == null || pickupPrefab == null) return;

        Buffer.Clear();
        table.Roll(Buffer);

        foreach (var item in Buffer)
        {
            Vector3 offset = new Vector3(Random.Range(-0.4f, 0.4f), Random.Range(0f, 0.4f), 0f);
            var pickup = Object.Instantiate(pickupPrefab, position + offset, Quaternion.identity);
            pickup.Setup(item);
        }
    }
}
