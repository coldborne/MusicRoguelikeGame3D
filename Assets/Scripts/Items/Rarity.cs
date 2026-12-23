using UnityEngine;

[CreateAssetMenu(fileName = "Rarity", menuName = "Music Roguelike/Rarity")]
public class Rarity : ScriptableObject
{
    [SerializeField] private string _title;
    [SerializeField, Min(0f)] private float _weight = 1f;
    [SerializeField] private Color _color = Color.white;

    public string Title => _title;
    public float Weight => _weight;
    public Color Color => _color;
}
