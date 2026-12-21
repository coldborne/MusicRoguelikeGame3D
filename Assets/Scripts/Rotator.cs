using UnityEngine;

public class Rotator : MonoBehaviour
{
    [SerializeField] private float _speed = 10f;

    public void Rotate(float angle)
    {
        transform.Rotate(transform.up, angle * _speed, Space.World);
    }

    public void RotateTowards(Vector3 direction)
    {
        Vector3 horizontalDirection = Vector3.ProjectOnPlane(direction, transform.up);

        if (horizontalDirection == Vector3.zero)
        {
            return;
        }

        Quaternion rotation = Quaternion.LookRotation(horizontalDirection);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, rotation, _speed * Time.deltaTime);
    }
}
