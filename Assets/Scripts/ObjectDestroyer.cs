using UnityEngine;

public class ObjectDestroyer : MonoBehaviour
{
    public void DestroyObject(GameObject destroyableObject)
    {
        Destroy(destroyableObject.gameObject);
    }
}
