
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
        ProductInventory inventory =
            other.GetComponentInParent<ProductInventory>();

        if (inventory == null ||
            inventory.Count == 0 ||
            marketStorage == null)
        {
            return;
        }

        int itemsBefore = inventory.Count;

        inventory.DeliverAll(marketStorage);

        // Play once if at least one item was delivered.
        if (inventory.Count < itemsBefore &&
            AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayItemDeposit();
        }
    }
}
