using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] private GameObject _leaf;

    public void Open()
    {
        _leaf.SetActive(false);
    }

    public void Close()
    {
        _leaf.SetActive(true);
    }
}
