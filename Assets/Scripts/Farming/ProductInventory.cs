
using System;
using System.Collections.Generic;
using UnityEngine;

public class ProductInventory : MonoBehaviour
{
    [SerializeField, Min(1)] private int capacity = 3;

    private readonly List<ProductType> products = new List<ProductType>();

    public IReadOnlyList<ProductType> Products => products;
    public int Count => products.Count;
    public int Capacity => capacity;
    public bool IsFull => Count >= capacity;

    public event Action OnInventoryChanged;

    public bool TryAdd(ProductType product)
    {
        if (IsFull)
        {
            Debug.Log("Inventory is full.");
            return false;
        }

        products.Add(product);
        OnInventoryChanged?.Invoke();

        Debug.Log(
            $"Collected {product}. Inventory: {Count}/{capacity}"
        );

        return true;
    }

    public void DeliverAll(MarketStorage storage)
    {
        if (storage == null || Count == 0)
            return;

        foreach (ProductType product in products)
        {
            storage.Add(product);
        }

        products.Clear();
        OnInventoryChanged?.Invoke();

        Debug.Log("All products delivered to the market.");
    }
}
