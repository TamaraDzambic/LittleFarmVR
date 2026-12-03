
using UnityEngine;

public enum ToolType
{
    None,
    SeedBag,
    WateringCan,
    Sickle,
    CornBag,
    EggCrate
}

public class ToolManager : MonoBehaviour
{
    [SerializeField] private Transform heldToolAnchor;

    public ToolType CurrentTool { get; private set; } = ToolType.None;

    private ToolPickup currentPickup;
    private GameObject heldModel;

    public void PickUp(ToolPickup pickup)
    {
        if (pickup == null || currentPickup == pickup)
            return;

        DropTool();

        currentPickup = pickup;
        CurrentTool = pickup.ToolType;

        pickup.SetPickedUp(true);

        heldModel = Instantiate(
            pickup.Visual.gameObject,
            heldToolAnchor
        );

        foreach (Collider col in
                 heldModel.GetComponentsInChildren<Collider>(true))
        {
            col.enabled = false;
        }

        heldModel.SetActive(true);
        heldModel.transform.localPosition = Vector3.zero;
        heldModel.transform.localRotation = Quaternion.identity;
        heldModel.transform.localScale = pickup.HeldScale;

        // Play only after the tool has been picked up.
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayToolPickup();
    }

    public void DropTool()
    {
        bool hadTool =
            currentPickup != null ||
            heldModel != null;

        if (heldModel != null)
            Destroy(heldModel);

        if (currentPickup != null)
            currentPickup.SetPickedUp(false);

        heldModel = null;
        currentPickup = null;
        CurrentTool = ToolType.None;

        // Avoid playing a drop sound when no tool was held.
        if (hadTool && AudioManager.Instance != null)
            AudioManager.Instance.PlayToolDrop();
    }
}
