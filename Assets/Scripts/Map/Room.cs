using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Room : MonoBehaviour
{
    [SerializeField] private Vector3 _size;
    [SerializeField] private Doorway[] _doorways;

    public event Action<Room> Cleared;

    public int FromStartDistance { get; private set; }
    public bool IsCleared { get; private set; }

    public void Init(int distanceFromStart)
    {
        FromStartDistance = distanceFromStart;
    }

    public void Clear()
    {
        if (IsCleared)
        {
            return;
        }

        IsCleared = true;
        OpenDoors();
        Cleared?.Invoke(this);
    }

    public void OpenDoors()
    {
        foreach (Doorway doorway in GetConnectedDoorways())
        {
            doorway.OpenDoor();
        }
    }

    public void CloseDoors()
    {
        foreach (Doorway doorway in GetConnectedDoorways())
        {
            doorway.CloseDoor();
        }
    }

    public Doorway[] GetConnectedDoorways()
    {
        List<Doorway> connectedDoorways = new List<Doorway>();

        foreach (Doorway doorway in _doorways)
        {
            if (doorway.IsConnected)
            {
                connectedDoorways.Add(doorway);
            }
        }

        return connectedDoorways.ToArray();
    }

    public Doorway[] GetFreeDoorways()
    {
        List<Doorway> freeDoorways = new List<Doorway>();

        foreach (Doorway doorway in _doorways)
        {
            if (doorway.IsConnected == false)
            {
                freeDoorways.Add(doorway);
            }
        }

        return freeDoorways.ToArray();
    }

    public Bounds GetBounds(Vector3 position, Quaternion rotation)
    {
        Vector3 rotatedSize = rotation * _size;

        Vector3 size = new Vector3(
            Mathf.Abs(rotatedSize.x),
            Mathf.Abs(rotatedSize.y),
            Mathf.Abs(rotatedSize.z));

        return new Bounds(position + Vector3.up * size.y / 2f, size);
    }
}
