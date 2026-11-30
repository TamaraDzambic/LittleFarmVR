
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OrderHUD : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private OrderManager orderManager;
    [SerializeField] private RectTransform orderPanel;
    [SerializeField] private TMP_Text orderTitle;

    [Header("Order rows")]
    [SerializeField] private GameObject[] rows = new GameObject[4];
    [SerializeField] private Image[] productIcons = new Image[4];
    [SerializeField] private TMP_Text[] productNames = new TMP_Text[4];
    [SerializeField] private TMP_Text[] progressTexts = new TMP_Text[4];

    [Header("Product icons")]
    [SerializeField] private Sprite carrotIcon;
    [SerializeField] private Sprite tomatoIcon;
    [SerializeField] private Sprite onionIcon;
    [SerializeField] private Sprite eggIcon;

    [Header("Animation")]
    [SerializeField, Min(0.01f)]
    private float slideDuration = 0.5f;

    [SerializeField]
    private float extraOffscreenDistance = 30f;

    private Vector2 visiblePosition;
    private Coroutine animationCoroutine;

    private void Awake()
    {
        if (orderPanel == null)
            return;

        visiblePosition = orderPanel.anchoredPosition;
        orderPanel.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        if (orderManager == null)
            return;

        orderManager.OnOrderStarted += ShowOrder;
        orderManager.OnOrderUpdated += UpdateOrder;
        orderManager.OnOrderCompleted += HideOrder;
        orderManager.OnOrderCancelled += CancelOrder;

        // Also handle an order that was created
        // while this HUD was inactive.
        if (orderManager.ActiveOrder != null)
            ShowOrder(orderManager.ActiveOrder);
    }

    private void OnDisable()
    {
        if (orderManager == null)
            return;

        orderManager.OnOrderStarted -= ShowOrder;
        orderManager.OnOrderUpdated -= UpdateOrder;
        orderManager.OnOrderCompleted -= HideOrder;
        orderManager.OnOrderCancelled -= CancelOrder;
    }

    private void ShowOrder(CustomerOrder order)
    {
        if (orderPanel == null || order == null)
            return;

        UpdateOrder(order);
        StopCurrentAnimation();

        orderPanel.gameObject.SetActive(true);
        orderPanel.anchoredPosition = GetHiddenPosition();

        animationCoroutine = StartCoroutine(
            SlideTo(visiblePosition, false)
        );
    }

    private void UpdateOrder(CustomerOrder order)
    {
        if (order == null)
            return;

        if (orderTitle != null)
            orderTitle.text = $"ORDER #{order.Number}";

        for (int i = 0; i < rows.Length; i++)
        {
            if (rows[i] == null)
                continue;

            bool hasItem = i < order.Items.Count;
            rows[i].SetActive(hasItem);

            if (!hasItem)
                continue;

            OrderItem item = order.Items[i];

            if (i < productIcons.Length &&
                productIcons[i] != null)
            {
                productIcons[i].sprite = GetIcon(item.Product);
                productIcons[i].preserveAspect = true;
            }

            if (i < productNames.Length &&
                productNames[i] != null)
            {
                productNames[i].text = item.Product.ToString();
            }

            if (i < progressTexts.Length &&
                progressTexts[i] != null)
            {
                progressTexts[i].text =
                    $"{item.Delivered}/{item.Required}";

                progressTexts[i].color = item.IsComplete
                    ? new Color(0.20f, 0.60f, 0.35f)
                    : Color.black;
            }
        }
    }

    private void HideOrder(CustomerOrder order)
    {
        if (orderPanel == null)
            return;

        StopCurrentAnimation();

        animationCoroutine = StartCoroutine(
            SlideTo(GetHiddenPosition(), true)
        );
    }

    private void CancelOrder(CustomerOrder order)
    {
        if (orderPanel == null)
            return;

        StopCurrentAnimation();

        // Skip should remove Order #0 immediately.
        orderPanel.anchoredPosition = GetHiddenPosition();
        orderPanel.gameObject.SetActive(false);

        Debug.Log($"Order #{order.Number} removed from HUD.");
    }

    private Vector2 GetHiddenPosition()
    {
        float panelWidth = orderPanel.rect.width;

        return new Vector2(
            -panelWidth - extraOffscreenDistance,
            visiblePosition.y
        );
    }

    private IEnumerator SlideTo(
        Vector2 target,
        bool hideAfter)
    {
        Vector2 start = orderPanel.anchoredPosition;
        float elapsed = 0f;

        while (elapsed < slideDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(
                elapsed / slideDuration
            );

            t = t * t * (3f - 2f * t);

            orderPanel.anchoredPosition =
                Vector2.Lerp(start, target, t);

            yield return null;
        }

        orderPanel.anchoredPosition = target;

        if (hideAfter)
            orderPanel.gameObject.SetActive(false);

        animationCoroutine = null;
    }

    private void StopCurrentAnimation()
    {
        if (animationCoroutine == null)
            return;

        StopCoroutine(animationCoroutine);
        animationCoroutine = null;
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
