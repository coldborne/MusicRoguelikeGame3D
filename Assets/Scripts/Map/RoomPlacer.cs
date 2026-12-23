using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RoomPlacer
{
    private const float OverlapTolerance = 0.1f;

    private readonly Transform _parent;
    private readonly List<Room> _rooms = new List<Room>();
    private readonly List<Bounds> _occupiedBounds = new List<Bounds>();

    public RoomPlacer(Transform parent)
    {
        _parent = parent;
    }

    public IReadOnlyList<Room> Rooms => _rooms;

    public Room PlaceFirst(Room roomPrefab)
    {
        int distanceFromStart = 0;

        return Place(roomPrefab, _parent.position, _parent.rotation, distanceFromStart);
    }

    public bool TryAttach(Room roomPrefab, IEnumerable<Room> placedRooms, out Room room)
    {
        foreach (Room placedRoom in placedRooms)
        {
            IEnumerable<Doorway> freeDoorways = placedRoom.GetFreeDoorways();

            foreach (Doorway freeDoorway in freeDoorways.Shuffle())
            {
                if (TryAttachToDoorway(roomPrefab, freeDoorway, placedRoom.FromStartDistance + 1, out room))
                {
                    return true;
                }
            }
        }

        room = null;

        return false;
    }

    private bool TryAttachToDoorway(Room roomPrefab, Doorway freeDoorway, int distanceFromStart, out Room room)
    {
        Doorway[] freeDoorways = roomPrefab.GetFreeDoorways();
        
        IEnumerable<int> doorwayIndexes = Enumerable.Range(0, freeDoorways.Length);

        foreach (int doorwayIndex in doorwayIndexes.Shuffle())
        {
            Doorway doorway = freeDoorways[doorwayIndex];

            CalculatePose(roomPrefab, doorway, freeDoorway,
                out Vector3 position, out Quaternion rotation);

            if (IsFree(roomPrefab.GetBounds(position, rotation)))
            {
                room = Place(roomPrefab, position, rotation, distanceFromStart);
                freeDoorways = room.GetFreeDoorways();
                doorway = freeDoorways[doorwayIndex];
                
                doorway.Connect();
                freeDoorway.Connect();

                return true;
            }
        }

        room = null;

        return false;
    }

    private void CalculatePose(Room roomPrefab, Doorway prefabDoorway, Doorway freeDoorway,
        out Vector3 position, out Quaternion rotation)
    {
        Transform prefabTransform = roomPrefab.transform;
        Vector3 localPosition = prefabTransform.InverseTransformPoint(prefabDoorway.transform.position);
        Quaternion localRotation = Quaternion.Inverse(prefabTransform.rotation) * prefabDoorway.transform.rotation;

        Quaternion oppositeRotation = Quaternion.LookRotation(-freeDoorway.transform.forward, Vector3.up);

        rotation = oppositeRotation * Quaternion.Inverse(localRotation);
        position = freeDoorway.transform.position - rotation * localPosition;
    }

    private bool IsFree(Bounds bounds)
    {
        bounds.Expand(-OverlapTolerance);

        return _occupiedBounds.Any(occupiedBounds => occupiedBounds.Intersects(bounds)) == false;
    }

    private Room Place(Room roomPrefab, Vector3 position, Quaternion rotation, int distanceFromStart)
    {
        Room room = Object.Instantiate(roomPrefab, position, rotation, _parent);
        room.Init(distanceFromStart);

        _rooms.Add(room);
        _occupiedBounds.Add(room.GetBounds(position, rotation));

        return room;
    }
}
