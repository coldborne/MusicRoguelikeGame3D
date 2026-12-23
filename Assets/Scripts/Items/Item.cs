using UnityEngine;

public abstract class Item : ScriptableObject
{
    [SerializeField] private string _title;
    [SerializeField, TextArea] private string _description;
    [SerializeField] private Rarity _rarity;

    public string Title => _title;
    public string Description => _description;
    public Rarity Rarity => _rarity;
}
