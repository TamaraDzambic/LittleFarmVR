
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class ChickenFeedingZone : MonoBehaviour
{
    [SerializeField] private ChickenController chickenController;

    private void OnTriggerEnter(Collider other)
    {
        CheckPlayer(other);
    }

    private void OnTriggerStay(Collider other)
    {
        CheckPlayer(other);
    }

    private void CheckPlayer(Collider other)
    {
        ToolManager tools = other.GetComponentInParent<ToolManager>();

        if (tools == null || chickenController == null)
            return;

        switch (tools.CurrentTool)
        {
            case ToolType.CornBag:
                chickenController.Feed();
                break;

            case ToolType.EggCrate:
                ProductInventory inventory =
                    tools.GetComponent<ProductInventory>();

                chickenController.TryCollect(inventory);
                break;
        }
    }
}
