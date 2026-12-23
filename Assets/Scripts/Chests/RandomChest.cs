using System.Collections.Generic;
using UnityEngine;

public class RandomChest : Chest
{
    [SerializeField] private LootTable _lootTable;
    [SerializeField, Min(1)] private int _itemCount = 3;

    protected override IReadOnlyList<Item> CreateItems()
    {
        return _lootTable.GetRandomItems(_itemCount);
    }
}
