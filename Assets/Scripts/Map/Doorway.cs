using UnityEngine;

public class Doorway : MonoBehaviour
{
    [SerializeField] private Door _door;
    [SerializeField] private Wall _wall;

    [field: System.NonSerialized]
    public bool IsConnected { get; private set; }

    public void Connect()
    {
        IsConnected = true;

        _door.gameObject.SetActive(true);
        _wall.gameObject.SetActive(false);
    }

    public void OpenDoor()
    {
        _door.Open();
    }

    public void CloseDoor()
    {
        _door.Close();
    }

    private void OnDrawGizmos()
    {
        const float ArrowLength = 2f;
        const float PointRadius = 0.3f;

        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(transform.position, PointRadius);
        Gizmos.DrawRay(transform.position, transform.forward * ArrowLength);
    }
}
