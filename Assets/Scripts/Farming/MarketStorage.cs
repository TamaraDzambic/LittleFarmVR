
using System;
using UnityEngine;

public class MarketStorage : MonoBehaviour
{
    public int Carrots { get; private set; }
    public int Tomatoes { get; private set; }
    public int Onions { get; private set; }
    public int Eggs { get; private set; }

    public int Total => Carrots + Tomatoes + Onions + Eggs;

    public event Action OnStorageChanged;

    public void Add(ProductType product)
    {
        switch (product)
        {
            case ProductType.Carrot:
                Carrots++;
                break;

            case ProductType.Tomato:
                Tomatoes++;
                break;

            case ProductType.Onion:
                Onions++;
                break;

            case ProductType.Egg:
                Eggs++;
                break;

            default:
                return;
        }

        Debug.Log($"Added {product} to market storage.");

        OnStorageChanged?.Invoke();
    }

    public int GetCount(ProductType product)
    {
        switch (product)
        {
            case ProductType.Carrot:
                return Carrots;

            case ProductType.Tomato:
                return Tomatoes;

            case ProductType.Onion:
                return Onions;

            case ProductType.Egg:
                return Eggs;

            default:
                return 0;
        }
    }

    public bool TryRemove(ProductType product)
    {
        if (GetCount(product) <= 0)
            return false;

        switch (product)
        {
            case ProductType.Carrot:
                Carrots--;
                break;

            case ProductType.Tomato:
                Tomatoes--;
                break;

            case ProductType.Onion:
                Onions--;
                break;

            case ProductType.Egg:
                Eggs--;
                break;

            default:
                return false;
        }

        OnStorageChanged?.Invoke();
        return true;
    }
}
