using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "Loot Table", menuName = "Music Roguelike/Loot Table")]
public class LootTable : ScriptableObject
{
    [SerializeField] private Item[] _items;

    public List<Item> GetRandomItems(int itemCount)
    {
        List<Item> availableItems = new List<Item>(_items);
        List<Item> randomItems = new List<Item>();

        while (randomItems.Count < itemCount && availableItems.Count > 0)
        {
            Item item = GetRandomItem(availableItems);

            availableItems.Remove(item);
            randomItems.Add(item);
        }

        return randomItems;
    }

    private Item GetRandomItem(List<Item> availableItems)
    {
        List<Rarity> rarities = availableItems.Select(item => item.Rarity).Distinct().ToList();
        Rarity rarity = GetRandomRarity(rarities);
        List<Item> suitableItems = availableItems.Where(item => item.Rarity == rarity).ToList();

        return suitableItems[Random.Range(0, suitableItems.Count)];
    }

    private Rarity GetRandomRarity(List<Rarity> rarities)
    {
        float randomWeight = Random.Range(0f, rarities.Sum(rarity => rarity.Weight));

        foreach (Rarity rarity in rarities)
        {
            randomWeight -= rarity.Weight;

            if (randomWeight < 0f)
            {
                return rarity;
            }
        }

        return rarities[rarities.Count - 1];
    }
}
