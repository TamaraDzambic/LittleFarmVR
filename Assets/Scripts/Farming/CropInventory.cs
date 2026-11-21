
using System;
using System.Collections.Generic;
using UnityEngine;

public class CropInventory : MonoBehaviour
{
    [SerializeField, Min(1)] private int capacity = 3;

    private readonly List<CropType> crates = new List<CropType>();

    public IReadOnlyList<CropType> Crates => crates;
    public int Count => crates.Count;
    public int Capacity => capacity;
    public bool IsFull => Count >= capacity;

    public event Action OnInventoryChanged;

    public bool TryAdd(CropType crop)
    {
        if (IsFull)
            return false;

        crates.Add(crop);
        OnInventoryChanged?.Invoke();

        Debug.Log($"Collected {crop}. Inventory: {Count}/{capacity}");
        return true;
    }

    public void DeliverAll(MarketStorage storage)
    {
        if (storage == null || Count == 0)
            return;

        foreach (CropType crop in crates)
            storage.Add(crop);

        crates.Clear();
        OnInventoryChanged?.Invoke();

        Debug.Log("All crates delivered to the market.");
    }
}
