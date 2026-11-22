
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class ChickenBoundary : MonoBehaviour
{
    private void OnTriggerExit(Collider other)
    {
        ToolManager tools =
            other.GetComponentInParent<ToolManager>();

        if (tools == null)
            return;

        if (tools.CurrentTool == ToolType.CornBag ||
            tools.CurrentTool == ToolType.EggCrate)
        {
            tools.DropTool();
        }
    }
}
