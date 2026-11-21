
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class MarketDropOff : MonoBehaviour
{
    [SerializeField] private MarketStorage marketStorage;

    private void OnTriggerEnter(Collider other)
    {
        TryDeliver(other);
    }

    private void OnTriggerStay(Collider other)
    {
        TryDeliver(other);
    }

    private void TryDeliver(Collider other)
    {
        CropInventory inventory =
            other.GetComponentInParent<CropInventory>();

        if (inventory == null || inventory.Count == 0)
            return;

        inventory.DeliverAll(marketStorage);
    }
}
