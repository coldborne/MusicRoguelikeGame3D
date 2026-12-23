using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RoomBattle : MonoBehaviour
{
    [SerializeField] private Room _room;
    [SerializeField] private int _enemyCount = 3;
    [SerializeField] private Enemy[] _enemyPrefabs;

    [SerializeField, Min(0f)] private float _doorwayClearance = 3f;

    private Enemy[] _enemies;
    private List<Enemy> _aliveEnemies;
    private bool _isStarted;

    private void Awake()
    {
        Enemy enemyPrefab;
        Enemy enemy;
        int enemyIndex;

        _enemies = new Enemy[_enemyCount];

        for (int i = 0; i < _enemyCount; i++)
        {
            enemyIndex = Random.Range(0, _enemyPrefabs.Length);
            enemyPrefab = _enemyPrefabs[enemyIndex];

            enemy = Instantiate(enemyPrefab);
            _enemies[i] = enemy;
        }

        _aliveEnemies = new List<Enemy>(_enemies);
    }

    private void OnEnable()
    {
        foreach (Enemy enemy in _aliveEnemies)
        {
            enemy.Died += RemoveEnemy;
        }
    }

    private void OnDisable()
    {
        foreach (Enemy enemy in _aliveEnemies)
        {
            enemy.Died -= RemoveEnemy;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (_isStarted || _aliveEnemies.Count == 0)
        {
            return;
        }

        if (other.TryGetComponent(out Player player) && IsAwayFromDoorways(player.transform.position))
        {
            StartBattle(player);
        }
    }

    private bool IsAwayFromDoorways(Vector3 position)
    {
        return _room.GetConnectedDoorways().All(doorway =>
        {
            Vector3 offset = Vector3.ProjectOnPlane(position - doorway.transform.position, Vector3.up);

            return offset.magnitude >= _doorwayClearance;
        });
    }

    private void StartBattle(Player player)
    {
        _isStarted = true;

        foreach (Enemy enemy in _aliveEnemies)
        {
            enemy.SetTarget(player);
        }

        _room.CloseDoors();
    }

    private void RemoveEnemy(Enemy enemy)
    {
        enemy.Died -= RemoveEnemy;
        _aliveEnemies.Remove(enemy);

        if (_aliveEnemies.Count == 0)
        {
            _room.Clear();
        }
    }
}
