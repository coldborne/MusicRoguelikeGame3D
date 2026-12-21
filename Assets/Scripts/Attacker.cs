using System;
using UnityEngine;

public class Attacker : MonoBehaviour
{
    private int _damage;

    public void Init(int damage)
    {
        if (damage < 0)
        {
            throw new ArgumentOutOfRangeException();
        }

        _damage = damage;
    }

    public bool Attack(IDamagable target)
    {
        return target.TryGetDamage(_damage);
    }
}
