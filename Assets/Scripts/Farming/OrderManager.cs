
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OrderManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MarketStorage marketStorage;

    [Header("Order generation")]
    [SerializeField, Range(1, 4)] private int minProducts = 1;
    [SerializeField, Range(1, 4)] private int maxProducts = 4;
    [SerializeField, Min(1)] private int minQuantity = 1;
    [SerializeField, Min(1)] private int maxQuantity = 2;

    [Header("Time between orders")]
    [SerializeField, Min(0f)] private float minWaitTime = 1f;
    [SerializeField, Min(0f)] private float maxWaitTime = 5f;

    [Header("Order completion")]
    [SerializeField, Min(0f)]
    private float completedOrderDisplayTime = 3f;

    private readonly ProductType[] availableProducts =
    {
        ProductType.Carrot,
        ProductType.Tomato,
        ProductType.Onion,
        ProductType.Egg
    };

    private int nextOrderNumber = 1;
    private bool tutorialMode;
    private bool processingStorage;
    private bool completionPending;

    private Coroutine orderRoutine;
    private Coroutine completionRoutine;

    public CustomerOrder ActiveOrder { get; private set; }
    public bool IsTutorialMode => tutorialMode;

    public event Action<CustomerOrder> OnOrderStarted;
    public event Action<CustomerOrder> OnOrderUpdated;
    public event Action<CustomerOrder> OnOrderCompleted;
    public event Action<CustomerOrder> OnOrderCancelled;

    private void OnEnable()
    {
        if (marketStorage != null)
            marketStorage.OnStorageChanged += CheckStorage;
    }

    // Orders are started explicitly by the game/tutorial.
    // Nothing is generated while the main menu is open.

    public void BeginTutorialMode()
    {
        StopOrderLoop();
        ClearCurrentOrder();

        tutorialMode = true;
        nextOrderNumber = 1;

        Debug.Log("OrderManager: Tutorial mode enabled.");
    }

    public void CreateTutorialOrder()
    {
        if (!tutorialMode || ActiveOrder != null)
            return;

        List<OrderItem> items = new List<OrderItem>
        {
            new OrderItem(ProductType.Egg, 1),
            new OrderItem(ProductType.Tomato, 1)
        };

        ActiveOrder = new CustomerOrder(0, items);

        Debug.Log("Tutorial Order #0 started.");

        OnOrderStarted?.Invoke(ActiveOrder);

        // Keep the existing automatic delivery behavior.
        CheckStorage();
    }

    public void StartFreePlay()
    {
        tutorialMode = false;

        // Remove an unfinished tutorial order if skipped.
        if (ActiveOrder != null && ActiveOrder.Number == 0)
            ClearCurrentOrder();

        if (orderRoutine == null)
            orderRoutine = StartCoroutine(OrderLoop());

        Debug.Log("OrderManager: Free play enabled.");
    }

    private IEnumerator OrderLoop()
    {
        while (!tutorialMode)
        {
            float waitTime = UnityEngine.Random.Range(
                Mathf.Min(minWaitTime, maxWaitTime),
                Mathf.Max(minWaitTime, maxWaitTime)
            );

            Debug.Log($"Next order in {waitTime:F1}s.");

            yield return new WaitForSeconds(waitTime);

            if (tutorialMode)
                break;

            if (ActiveOrder == null)
                GenerateOrder();

            yield return new WaitUntil(
                () => ActiveOrder == null || tutorialMode
            );
        }

        orderRoutine = null;
    }

    private void GenerateOrder()
    {
        List<ProductType> shuffledProducts =
            new List<ProductType>(availableProducts);

        for (int i = 0; i < shuffledProducts.Count; i++)
        {
            int randomIndex = UnityEngine.Random.Range(
                i,
                shuffledProducts.Count
            );

            ProductType temp = shuffledProducts[i];
            shuffledProducts[i] = shuffledProducts[randomIndex];
            shuffledProducts[randomIndex] = temp;
        }

        int minCount = Mathf.Clamp(
            minProducts, 1, shuffledProducts.Count
        );

        int maxCount = Mathf.Clamp(
            maxProducts, minCount, shuffledProducts.Count
        );

        int productCount = UnityEngine.Random.Range(
            minCount, maxCount + 1
        );

        int minAmount = Mathf.Min(minQuantity, maxQuantity);
        int maxAmount = Mathf.Max(minQuantity, maxQuantity);

        List<OrderItem> items = new List<OrderItem>();

        for (int i = 0; i < productCount; i++)
        {
            int quantity = UnityEngine.Random.Range(
                minAmount, maxAmount + 1
            );

            items.Add(
                new OrderItem(shuffledProducts[i], quantity)
            );
        }

        ActiveOrder = new CustomerOrder(
            nextOrderNumber++, items
        );

        Debug.Log($"Order #{ActiveOrder.Number} started.");

        foreach (OrderItem item in items)
        {
            Debug.Log(
                $"Requested: {item.Product} x{item.Required}"
            );
        }

        OnOrderStarted?.Invoke(ActiveOrder);
        CheckStorage();
    }

    private void CheckStorage()
    {
        if (processingStorage ||
            completionPending ||
            ActiveOrder == null ||
            marketStorage == null)
        {
            return;
        }

        processingStorage = true;

        CustomerOrder order = ActiveOrder;
        bool changed = false;

        foreach (OrderItem item in order.Items)
        {
            while (!item.IsComplete &&
                   marketStorage.TryRemove(item.Product))
            {
                item.DeliverOne();
                changed = true;

                Debug.Log(
                    $"{item.Product}: " +
                    $"{item.Delivered}/{item.Required}"
                );
            }
        }

        processingStorage = false;

        if (changed)
            OnOrderUpdated?.Invoke(order);

        if (order.IsComplete && !completionPending)
        {
            completionPending = true;

            completionRoutine = StartCoroutine(
                CompleteOrderAfterDelay(order)
            );
        }
    }

    private IEnumerator CompleteOrderAfterDelay(
        CustomerOrder order)
    {
        Debug.Log(
            $"Order #{order.Number} completed. " +
            $"Displaying for {completedOrderDisplayTime}s."
        );

        yield return new WaitForSeconds(
            completedOrderDisplayTime
        );

        if (ActiveOrder != order)
        {
            completionRoutine = null;
            yield break;
        }

        Debug.Log($"Order #{order.Number} finished!");

        completionRoutine = null;

        OnOrderCompleted?.Invoke(order);

        if (ActiveOrder == order)
        {
            ActiveOrder = null;
            completionPending = false;
        }
    }

    private void ClearCurrentOrder()
    {
        if (completionRoutine != null)
        {
            StopCoroutine(completionRoutine);
            completionRoutine = null;
        }

        completionPending = false;
        processingStorage = false;

        if (ActiveOrder != null)
        {
            CustomerOrder cancelled = ActiveOrder;
            ActiveOrder = null;
            OnOrderCancelled?.Invoke(cancelled);
        }
    }

    private void StopOrderLoop()
    {
        if (orderRoutine != null)
        {
            StopCoroutine(orderRoutine);
            orderRoutine = null;
        }
    }

    private void OnDisable()
    {
        if (marketStorage != null)
            marketStorage.OnStorageChanged -= CheckStorage;

        StopOrderLoop();

        if (completionRoutine != null)
        {
            StopCoroutine(completionRoutine);
            completionRoutine = null;
        }
    }
}
