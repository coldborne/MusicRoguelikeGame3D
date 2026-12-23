using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] private List<Item> _items = new List<Item>();

    public event Action<Item> ItemAdded;

    public IReadOnlyList<Item> Items => _items;

    public void Add(Item item)
    {
        _items.Add(item);
        ItemAdded?.Invoke(item);
    }
}
