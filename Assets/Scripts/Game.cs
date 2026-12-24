using UnityEngine;

public class Game : MonoBehaviour
{
    private const int MaxSeed = 1000000;

    [SerializeField] private LevelGenerator _levelGenerator;
    [SerializeField, Min(LevelGenerator.MinRoomCount)] private int _minRoomCount = 3;
    [SerializeField, Min(LevelGenerator.MinRoomCount)] private int _maxRoomCount = 4;

    [SerializeField] private bool _isSeedFixed;
    [SerializeField, Min(0)] private int _fixedSeed;

    private Level _level;

    private void Start()
    {
        StartRun();
    }

    private void StartRun()
    {
        int seed = _isSeedFixed ? _fixedSeed : Random.Range(0, MaxSeed);
        GameRandom.Instance.SetSeed(seed);

        Debug.Log($"Сид забега: {seed}");

        CreateLevel();
    }

    [ContextMenu("Создать новый уровень")]
    private void CreateLevel()
    {
        if (Application.isPlaying == false)
        {
            Debug.LogWarning("Новый уровень создаётся только в режиме Play");
            return;
        }

        if (_level != null)
        {
            Destroy(_level.gameObject);
        }

        int roomCount = GameRandom.Instance.Range(_minRoomCount, _maxRoomCount + 1);

        if (_levelGenerator.TryGenerate(roomCount, out _level) == false)
        {
            Debug.LogError($"Не удалось создать уровень из {roomCount} комнат");
        }
    }
}