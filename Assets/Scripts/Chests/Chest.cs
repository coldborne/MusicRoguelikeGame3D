using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class Chest : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemPickup _itemPickupPrefab;
    [SerializeField] private Transform _lid;
    [SerializeField] private float _openedLidAngle = -110f;

    [SerializeField, Min(0f)] private float _dropDistance = 1.6f;
    [SerializeField, Min(0f)] private float _dropHeight = 0.8f;
    [SerializeField, Min(0f)] private float _dropAngleStep = 40f;

    private IReadOnlyList<Item> _items;

    public event Action<Chest> Opened;

    public bool IsOpened { get; private set; }
    public bool IsLocked { get; private set; }

    private void Awake()
    {
        _items = CreateItems();
    }

    public void Lock()
    {
        IsLocked = true;
    }

    public void Unlock()
    {
        IsLocked = false;
    }

    public void Interact(Player player)
    {
        if (IsOpened)
        {
            return;
        }

        if (IsLocked)
        {
            Debug.Log("Сундук заперт: сначала нужно зачистить комнату");
            return;
        }

        Open();
    }

    protected abstract IReadOnlyList<Item> CreateItems();

    private void Open()
    {
        IsOpened = true;
        _lid.localRotation = Quaternion.Euler(_openedLidAngle, 0f, 0f);

        DropItems(_items);
        Opened?.Invoke(this);
    }

    private void DropItems(IReadOnlyList<Item> items)
    {
        float firstAngle = -_dropAngleStep * (items.Count - 1) / 2f;

        for (int itemIndex = 0; itemIndex < items.Count; itemIndex++)
        {
            Quaternion rotation = transform.rotation * Quaternion.Euler(0f, firstAngle + _dropAngleStep * itemIndex, 0f);
            Vector3 offset = rotation * Vector3.forward * _dropDistance + Vector3.up * _dropHeight;

            ItemPickup itemPickup = Instantiate(_itemPickupPrefab, transform.position + offset, rotation, transform.parent);
            itemPickup.Init(items[itemIndex]);
        }
    }
}
