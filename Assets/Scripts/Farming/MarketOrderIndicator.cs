
using UnityEngine;

public class MarketOrderIndicator : MonoBehaviour
{
    [SerializeField] private OrderManager orderManager;
    [SerializeField] private GameObject farmerIcon;

    private void Start()
    {
        UpdateIndicator();
    }

    private void OnEnable()
    {
        if (orderManager == null)
            return;

        orderManager.OnOrderStarted += ShowIndicator;
        orderManager.OnOrderCompleted += HideIndicator;
        orderManager.OnOrderCancelled += HideIndicator;

        UpdateIndicator();
    }

    private void OnDisable()
    {
        if (orderManager == null)
            return;

        orderManager.OnOrderStarted -= ShowIndicator;
        orderManager.OnOrderCompleted -= HideIndicator;
        orderManager.OnOrderCancelled -= HideIndicator;
    }

    private void UpdateIndicator()
    {
        if (farmerIcon == null)
            return;

        farmerIcon.SetActive(
            orderManager != null &&
            orderManager.ActiveOrder != null
        );
    }

    private void ShowIndicator(CustomerOrder order)
    {
        if (farmerIcon != null)
            farmerIcon.SetActive(true);
    }

    private void HideIndicator(CustomerOrder order)
    {
        if (farmerIcon != null)
            farmerIcon.SetActive(false);
    }
}
