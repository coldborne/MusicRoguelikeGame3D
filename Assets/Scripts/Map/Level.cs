using System;
using UnityEngine;

public class Level : MonoBehaviour
{
    [SerializeField] private Room _startRoom;
    [SerializeField] private Room _bossRoom;
    [SerializeField] private Room[] _rooms;

    public event Action<Room> RoomCleared;
    public event Action BossRoomCleared;

    public void Init(Room startRoom, Room bossRoom, Room[] rooms)
    {
        _startRoom = startRoom;
        _bossRoom = bossRoom;
        _rooms = rooms;

        _bossRoom.Cleared += ReportBossRoomCleared;

        foreach (Room room in _rooms)
        {
            room.Cleared += ReportRoomCleared;
        }
    }

    private void OnDestroy()
    {
        foreach (Room room in _rooms)
        {
            room.Cleared -= ReportRoomCleared;
        }

        _bossRoom.Cleared -= ReportBossRoomCleared;
    }

    private void ReportRoomCleared(Room room)
    {
        RoomCleared?.Invoke(room);
    }

    private void ReportBossRoomCleared(Room room)
    {
         BossRoomCleared?.Invoke();
    }
}
