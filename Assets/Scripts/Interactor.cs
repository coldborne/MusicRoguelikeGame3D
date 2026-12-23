using UnityEngine;

public class Interactor : MonoBehaviour
{
    [SerializeField, Min(0f)] private float _radius = 2.5f;

    public void Interact(Player player)
    {
        IInteractable nearestInteractable = FindNearest();

        if (nearestInteractable != null)
        {
            nearestInteractable.Interact(player);
        }
    }

    private IInteractable FindNearest()
    {
        Collider[] colliders = Physics.OverlapSphere(
            transform.position, _radius, Physics.AllLayers, QueryTriggerInteraction.Collide);

        IInteractable nearestInteractable = null;
        float nearestDistance = float.MaxValue;

        foreach (Collider nearbyCollider in colliders)
        {
            IInteractable interactable = nearbyCollider.GetComponentInParent<IInteractable>();

            if (interactable != null)
            {
                float distance = Vector3.Distance(transform.position, nearbyCollider.transform.position);

                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestInteractable = interactable;
                }
            }
        }

        return nearestInteractable;
    }
}
