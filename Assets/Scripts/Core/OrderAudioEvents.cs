
using UnityEngine;

public class OrderAudioEvents : MonoBehaviour
{
    [SerializeField] private OrderManager orderManager;

    private void OnEnable()
    {
        if (orderManager == null)
            return;

        orderManager.OnOrderStarted += HandleOrderStarted;
        orderManager.OnOrderCompleted += HandleOrderCompleted;
    }

    private void OnDisable()
    {
        if (orderManager == null)
            return;

        orderManager.OnOrderStarted -= HandleOrderStarted;
        orderManager.OnOrderCompleted -= HandleOrderCompleted;
    }

    private void HandleOrderStarted(CustomerOrder order)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayNewOrder();
    }

    private void HandleOrderCompleted(CustomerOrder order)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayOrderCompleted();
    }
}
