using System;
using UnityEngine;

public class ObjectDestroyer : MonoBehaviour
{
    [SerializeField] private Player _player;

    private void OnEnable()
    {
        _player.Died += DestroyPlayer;
    }

    private void OnDisable()
    {
        _player.Died -= DestroyPlayer;
    }

    public void DestroyGameObject(GameObject destroyableObject)
    {
        Destroy(destroyableObject);
    }

    private void DestroyPlayer()
    {
        DestroyGameObject(_player.gameObject);
    }
}
