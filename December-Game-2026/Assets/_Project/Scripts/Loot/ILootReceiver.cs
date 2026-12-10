/// <summary>Implemented by anything that can collect loot (the player).</summary>
public interface ILootReceiver
{
    void ApplyLoot(LootItemData item);
}
