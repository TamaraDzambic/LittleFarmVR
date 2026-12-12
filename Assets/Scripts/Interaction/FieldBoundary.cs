
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class FieldBoundary : MonoBehaviour
{
    private void OnTriggerExit(Collider other)
    {
        ToolManager toolManager =
            other.GetComponentInParent<ToolManager>();

        if (toolManager != null)
        {
            toolManager.DropTool();
        }
    }
}
