
using UnityEngine;
using UnityEngine.UI;

public class InventoryHUD : MonoBehaviour
{
    [SerializeField] private ProductInventory inventory;

    [Header("Slots")]
    [SerializeField] private GameObject[] slots = new GameObject[3];
    [SerializeField] private Image[] icons = new Image[3];

    [Header("Product icons")]
    [SerializeField] private Sprite carrotIcon;
    [SerializeField] private Sprite tomatoIcon;
    [SerializeField] private Sprite onionIcon;
    [SerializeField] private Sprite eggIcon;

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
                icons[i].sprite = GetIcon(inventory.Products[i]);
            }
        }
    }

    private Sprite GetIcon(ProductType product)
    {
        switch (product)
        {
            case ProductType.Carrot:
                return carrotIcon;

            case ProductType.Tomato:
                return tomatoIcon;

            case ProductType.Onion:
                return onionIcon;

            case ProductType.Egg:
                return eggIcon;

            default:
                return null;
        }
    }
}
