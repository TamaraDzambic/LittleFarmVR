
using UnityEngine;
using UnityEngine.UI;

public class InventoryHUD : MonoBehaviour
{
    [SerializeField] private CropInventory inventory;

    [Header("Slots")]
    [SerializeField] private GameObject[] slots = new GameObject[3];
    [SerializeField] private Image[] icons = new Image[3];

    [Header("Crop icons")]
    [SerializeField] private Sprite carrotIcon;
    [SerializeField] private Sprite tomatoIcon;
    [SerializeField] private Sprite onionIcon;

    private void OnEnable()
    {
        if (inventory != null)
            inventory.OnInventoryChanged += Refresh;

        Refresh();
    }

    private void OnDisable()
    {
        if (inventory != null)
            inventory.OnInventoryChanged -= Refresh;
    }

    private void Refresh()
    {
        if (inventory == null)
            return;

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null)
                continue;

            bool occupied = i < inventory.Count;
            slots[i].SetActive(occupied);

            if (occupied && i < icons.Length && icons[i] != null)
            {
                icons[i].sprite =
                    GetIcon(inventory.Crates[i]);
            }
        }
    }

    private Sprite GetIcon(CropType crop)
    {
        switch (crop)
        {
            case CropType.Carrot:
                return carrotIcon;

            case CropType.Tomato:
                return tomatoIcon;

            case CropType.Onion:
                return onionIcon;

            default:
                return null;
        }
    }
}
