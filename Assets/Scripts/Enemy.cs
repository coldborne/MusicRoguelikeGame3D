using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] Attacker _attacker;
    [SerializeField] Player _player;

    [ContextMenu("Атаковать героя")]
    private void Attack()
    {
        _attacker.Attack(_player);
    }
}
