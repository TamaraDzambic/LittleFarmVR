
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ToolPickup : MonoBehaviour
{
    [SerializeField] private ToolType toolType;
    [SerializeField] private GameObject visual;
    [SerializeField] private Vector3 heldScale = Vector3.one;

    private Collider pickupCollider;

    public ToolType ToolType => toolType;
    public GameObject Visual => visual;
    public Vector3 HeldScale => heldScale;

    private void Awake()
    {
        pickupCollider = GetComponent<Collider>();
    }

    private void OnTriggerEnter(Collider other)
    {
        ToolManager manager = other.GetComponentInParent<ToolManager>();

        if (manager != null)
            manager.PickUp(this);
    }

    public void SetPickedUp(bool pickedUp)
    {
        visual.SetActive(!pickedUp);
        pickupCollider.enabled = !pickedUp;
    }
}
