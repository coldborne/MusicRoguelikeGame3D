using UnityEngine;

[CreateAssetMenu(fileName = "Healing Item", menuName = "Music Roguelike/Items/Healing Item")]
public class HealingItem : Item
{
    [SerializeField, Min(1)] private int _healValue = 25;

    public int HealValue => _healValue;
}
