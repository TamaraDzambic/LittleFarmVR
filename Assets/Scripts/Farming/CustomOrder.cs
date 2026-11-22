
using System;
using System.Collections.Generic;

[Serializable]
public class OrderItem
{
    public ProductType Product { get; private set; }
    public int Required { get; private set; }
    public int Delivered { get; private set; }

    public int Remaining => Required - Delivered;
    public bool IsComplete => Delivered >= Required;

    public OrderItem(ProductType product, int required)
    {
        Product = product;
        Required = required;
        Delivered = 0;
    }

    public void DeliverOne()
    {
        if (!IsComplete)
            Delivered++;
    }
}

[Serializable]
public class CustomerOrder
{
    public int Number { get; private set; }
    public List<OrderItem> Items { get; private set; }

    public bool IsComplete
    {
        get
        {
            foreach (OrderItem item in Items)
            {
                if (!item.IsComplete)
                    return false;
            }

            return true;
        }
    }

    public CustomerOrder(int number, List<OrderItem> items)
    {
        Number = number;
        Items = items;
    }
}
