using System;
using UnityEngine;

public class Attacker : MonoBehaviour
{
    [SerializeField, Min(1)] private int _damage;

    public bool Attack(IDamagable target)
    {
        return target.TryGetDamage(_damage);
    }
}
