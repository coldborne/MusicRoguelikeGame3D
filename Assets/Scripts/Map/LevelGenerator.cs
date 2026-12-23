using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    public const int MinRoomCount = 3;

    private const int RequiredRoomCount = 2;

    [SerializeField] private Room _startRoomPrefab;
    [SerializeField] private Room _bossRoomPrefab;
    [SerializeField] private Room[] _commonRoomPrefabs;
    [SerializeField, Min(1)] private int _maxAttemptCount = 20;

    public bool TryGenerate(int roomCount, out Level level)
    {
        level = null;

        if (roomCount < MinRoomCount)
        {
            return false;
        }

        for (int attemptIndex = 0; attemptIndex < _maxAttemptCount; attemptIndex++)
        {
            if (TryBuild(roomCount, out level))
            {
                return true;
            }
        }

        return false;
    }

    private bool TryBuild(int roomCount, out Level level)
    {
        GameObject levelObject = new GameObject(nameof(Level));
        levelObject.transform.SetPositionAndRotation(transform.position, transform.rotation);

        RoomPlacer roomPlacer = new RoomPlacer(levelObject.transform);
        Room startRoom = roomPlacer.PlaceFirst(_startRoomPrefab);

        if (TryPlaceCommonRooms(roomPlacer, roomCount - RequiredRoomCount) == false
            || TryPlaceBossRoom(roomPlacer, startRoom, out Room bossRoom) == false)
        {
            levelObject.SetActive(false);
            Destroy(levelObject);
            level = null;

            return false;
        }

        level = levelObject.AddComponent<Level>();
        level.Init(startRoom, bossRoom, roomPlacer.Rooms.ToArray());

        return true;
    }

    private bool TryPlaceCommonRooms(RoomPlacer roomPlacer, int commonRoomCount)
    {
        List<Room> usedPrefabs = new List<Room>();

        for (int roomIndex = 0; roomIndex < commonRoomCount; roomIndex++)
        {
            if (TryPlaceCommonRoom(roomPlacer, usedPrefabs) == false)
            {
                return false;
            }
        }

        return true;
    }

    private bool TryPlaceCommonRoom(RoomPlacer roomPlacer, List<Room> usedPrefabs)
    {
        IEnumerable<Room> rarelyUsedFirst = _commonRoomPrefabs
            .Shuffle()
            .OrderBy(prefab => usedPrefabs.Count(usedPrefab => usedPrefab == prefab));

        foreach (Room roomPrefab in rarelyUsedFirst)
        {
            if (roomPlacer.TryAttach(roomPrefab, roomPlacer.Rooms.Shuffle(), out _))
            {
                usedPrefabs.Add(roomPrefab);

                return true;
            }
        }

        return false;
    }

    private bool TryPlaceBossRoom(RoomPlacer roomPlacer, Room startRoom, out Room bossRoom)
    {
        List<Room> farthestFirst = roomPlacer.Rooms
            .Where(room => room != startRoom)
            .Shuffle()
            .OrderByDescending(room => room.FromStartDistance)
            .ToList();

        return roomPlacer.TryAttach(_bossRoomPrefab, farthestFirst, out bossRoom);
    }
}
