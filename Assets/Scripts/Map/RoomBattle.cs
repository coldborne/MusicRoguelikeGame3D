using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RoomBattle : MonoBehaviour
{
    [SerializeField] private Room _room;
    [SerializeField] private int _enemyCount = 3;
    [SerializeField] private Enemy[] _enemyPrefabs;

    [SerializeField] private Transform[] _spawnPoints;
    [SerializeField] private Transform _enemiesContainer;

    [SerializeField, Min(0f)] private float _doorwayClearance = 3f;

    private List<Enemy> _aliveEnemies;
    private bool _isStarted;

    private void Awake()
    {
        _aliveEnemies = new List<Enemy>();

        foreach (Transform spawnPoint in _spawnPoints.Shuffle().Take(_enemyCount))
        {
            int enemyPrefabIndex = GameRandom.Instance.Range(0, _enemyPrefabs.Length);
            Enemy enemyPrefab = _enemyPrefabs[enemyPrefabIndex];
            Enemy enemy = Instantiate(enemyPrefab, spawnPoint.position, spawnPoint.rotation, _enemiesContainer);
            _aliveEnemies.Add(enemy);
        }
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
