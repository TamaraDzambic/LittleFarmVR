
using UnityEngine;

public class MarketOrderIndicator : MonoBehaviour
{
    [SerializeField] private OrderManager orderManager;
    [SerializeField] private GameObject farmerIcon;

    private void Start()
    {
        if (farmerIcon != null)
            farmerIcon.SetActive(
                orderManager != null &&
                orderManager.ActiveOrder != null
            );
    }

    private void OnEnable()
    {
        if (orderManager == null)
            return;

        orderManager.OnOrderStarted += ShowIndicator;
        orderManager.OnOrderCompleted += HideIndicator;
    }

    private void OnDisable()
    {
        if (orderManager == null)
            return;

        orderManager.OnOrderStarted -= ShowIndicator;
        orderManager.OnOrderCompleted -= HideIndicator;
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
