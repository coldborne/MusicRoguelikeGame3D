using UnityEngine;

public class Level : MonoBehaviour
{
    private Room _startRoom;
    private Room _bossRoom;

    private Room[] _rooms;

    public void Init(Room startRoom, Room bossRoom, Room[] rooms)
    {
        _startRoom = startRoom;
        _bossRoom = bossRoom;
        _rooms = rooms;
    }

}
