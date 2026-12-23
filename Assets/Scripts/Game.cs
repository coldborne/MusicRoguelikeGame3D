using UnityEngine;

public class Game : MonoBehaviour
{
    [SerializeField] private LevelGenerator _levelGenerator;
    [SerializeField, Min(LevelGenerator.MinRoomCount)] private int _minRoomCount = 3;
    [SerializeField, Min(LevelGenerator.MinRoomCount)] private int _maxRoomCount = 4;

    private Level _level;

    private void Awake()
    {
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

        int roomCount = Random.Range(_minRoomCount, _maxRoomCount + 1);

        if (_levelGenerator.TryGenerate(roomCount, out _level) == false)
        {
            Debug.LogError($"Не удалось создать уровень из {roomCount} комнат");
        }
    }
}
