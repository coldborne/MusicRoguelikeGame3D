using System.Collections;
using UnityEngine;

public class RoomReward : MonoBehaviour
{
    [SerializeField] private Room _room;
    [SerializeField] private Chest _chestPrefab;
    [SerializeField, Range(0f, 1f)] private float _chestChance = 1f;
    [SerializeField] private bool _isChestVisibleBeforeClearing;
    [SerializeField] private Vector3 _requiredSpace = new Vector3(1.6f, 1f, 1.6f);

    private Chest _chest;

    private void Awake()
    {
        if (GameRandom.Instance.IsLucky(_chestChance))
        {
            CreateChest();
        }
    }

    private void OnEnable()
    {
        _room.Cleared += GiveReward;
    }

    private void OnDisable()
    {
        _room.Cleared -= GiveReward;
    }

    private void Start()
    {
        if (_isChestVisibleBeforeClearing && IsChestDropped())
        {
            CreateChest();
            _chest.Lock();
        }
    }

    private void GiveReward(Room room)
    {
        if (_isChestVisibleBeforeClearing)
        {
            UnlockChest();
        }
        else if (IsChestDropped())
        {
            StartCoroutine(CreateChestWhenSpaceIsFree());
        }
    }

    private void UnlockChest()
    {
        if (_chest != null)
        {
            _chest.Unlock();
        }
    }

    private bool IsChestDropped()
    {
        return _chestChance > 0f && Random.value <= _chestChance;
    }

    private IEnumerator CreateChestWhenSpaceIsFree()
    {
        yield return new WaitWhile(IsSpaceOccupied);

        CreateChest();
    }

    private bool IsSpaceOccupied()
    {
        const float GroundClearance = 0.1f;

        Vector3 center = transform.position + Vector3.up * (_requiredSpace.y / 2f + GroundClearance);

        return Physics.CheckBox(
            center, _requiredSpace / 2f, transform.rotation, Physics.AllLayers, QueryTriggerInteraction.Ignore);
    }

    private void CreateChest()
    {
        _chest = Instantiate(_chestPrefab, transform.position, transform.rotation, transform);
    }
}
