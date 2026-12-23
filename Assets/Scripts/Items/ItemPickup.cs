using UnityEngine;

public class ItemPickup : MonoBehaviour, IInteractable
{
    [SerializeField] private Renderer _renderer;

    private Item _item;

    public void Init(Item item)
    {
        _item = item;
        name = item.Title;
        _renderer.material.color = item.Rarity.Color;
    }

    public void Interact(Player player)
    {
        if (_item == null)
        {
            return;
        }
        
        Item item = _item;
        _item = null;

        player.Take(item);
        Debug.Log($"Получен предмет: {item.Title} ({item.Rarity.Title})");

        Destroy(gameObject);
    }
}
