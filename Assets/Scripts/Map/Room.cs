using UnityEngine;

public class Room : MonoBehaviour
{
    private Ground _ground;
    private Wall[] _walls;
    private Door _enterDoor;
    private Door _exitDoor;

    public void Init(Ground ground, Wall[] walls, Door enterDoor, Door exitDoor)
    {
        _ground = ground;
        _walls = walls;
        _enterDoor = enterDoor;
        _exitDoor = exitDoor;
    }
}
