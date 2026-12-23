using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [SerializeField, Min(1)] private int _minRoomCount;

    public bool TryGenerate(int roomCount, out Level level)
    {
        if (roomCount < _minRoomCount)
        {
            level = null;
            return false;
        }

        GameObject emptyLevel = new GameObject("Level", typeof(Level));
        level = emptyLevel.GetComponent<Level>();

        level.Init();

        return true;
    }
}
