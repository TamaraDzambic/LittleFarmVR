
using System;
using System.Collections;
using TMPro;
using UnityEngine;

public enum CropState
{
    Empty,
    Planted,
    Growing,
    Ready
}

[RequireComponent(typeof(BoxCollider))]
public class CropPlot : MonoBehaviour
{
    public static event Action<CropPlot, ProductType> OnCropPlanted;
    public static event Action<CropPlot, ProductType> OnCropWatered;
    public static event Action<CropPlot, ProductType> OnCropReady;
    public static event Action<CropPlot, ProductType> OnCropHarvested;

    [Header("Status indicator")]
    [SerializeField] private GameObject statusIndicator;
    [SerializeField] private GameObject carrotIcon;
    [SerializeField] private GameObject tomatoIcon;
    [SerializeField] private GameObject onionIcon;
    [SerializeField] private TMP_Text wateringText;

    [Header("Crop visuals")]
    [SerializeField] private GameObject grassVisual;
    [SerializeField] private GameObject readyCarrot;
    [SerializeField] private GameObject readyTomato;
    [SerializeField] private GameObject readyOnion;

    [Header("Growth times")]
    [SerializeField] private float carrotGrowthTime = 10f;
    [SerializeField] private float tomatoGrowthTime = 15f;
    [SerializeField] private float onionGrowthTime = 20f;

    public CropState State { get; private set; } = CropState.Empty;
    public ProductType? PlantedCrop { get; private set; }

    private ToolManager playerTools;
    private ProductInventory playerInventory;
    private bool playerInside;

    private void Start()
    {
        statusIndicator.SetActive(false);

        SetActive(grassVisual, false);
        SetActive(readyCarrot, false);
        SetActive(readyTomato, false);
        SetActive(readyOnion, false);
    }

    private void OnTriggerEnter(Collider other)
    {
        CheckPlayer(other);
    }

    private void OnTriggerStay(Collider other)
    {
        CheckPlayer(other);
    }

    private void OnTriggerExit(Collider other)
    {
        ToolManager tools =
            other.GetComponentInParent<ToolManager>();

        if (tools == null || tools != playerTools)
            return;

        playerInside = false;
        playerTools = null;
        playerInventory = null;

        PlantingMenu.Instance?.CloseFor(this);
    }

    private void CheckPlayer(Collider other)
    {
        ToolManager tools =
            other.GetComponentInParent<ToolManager>();

        if (tools == null)
            return;

        playerTools = tools;
        playerInventory = tools.GetComponent<ProductInventory>();
        playerInside = true;

        switch (State)
        {
            case CropState.Empty:
                TryOpenPlantingMenu();
                break;

            case CropState.Planted:
                if (playerTools.CurrentTool == ToolType.WateringCan)
                    Water();
                break;

            case CropState.Ready:
                if (playerTools.CurrentTool == ToolType.Sickle)
                    Harvest();
                break;
        }
    }

    private void TryOpenPlantingMenu()
    {
        if (!playerInside || playerTools == null)
            return;

        if (State == CropState.Empty &&
            playerTools.CurrentTool == ToolType.SeedBag)
        {
            PlantingMenu.Instance?.OpenFor(this);
        }
        else
        {
            PlantingMenu.Instance?.CloseFor(this);
        }
    }

    public void Plant(ProductType crop)
    {
        if (State != CropState.Empty ||
            !playerInside ||
            playerTools == null ||
            playerTools.CurrentTool != ToolType.SeedBag ||
            crop == ProductType.Egg)
        {
            return;
        }

        PlantedCrop = crop;
        State = CropState.Planted;

        SetActive(grassVisual, true);
        statusIndicator.SetActive(true);

        carrotIcon.SetActive(crop == ProductType.Carrot);
        tomatoIcon.SetActive(crop == ProductType.Tomato);
        onionIcon.SetActive(crop == ProductType.Onion);

        wateringText.text = "Need watering";

        PlantingMenu.Instance?.CloseFor(this);

        Debug.Log($"{crop} planted.");

        OnCropPlanted?.Invoke(this, crop);
    }

    private void Water()
    {
        if (State != CropState.Planted ||
            !PlantedCrop.HasValue)
        {
            return;
        }

        ProductType crop = PlantedCrop.Value;
        State = CropState.Growing;

        carrotIcon.SetActive(false);
        tomatoIcon.SetActive(false);
        onionIcon.SetActive(false);

        float growthTime = GetGrowthTime(crop);
        StartCoroutine(Grow(growthTime));

        Debug.Log($"{crop} watered.");

        OnCropWatered?.Invoke(this, crop);
    }

    private float GetGrowthTime(ProductType crop)
    {
        switch (crop)
        {
            case ProductType.Carrot:
                return carrotGrowthTime;

            case ProductType.Tomato:
                return tomatoGrowthTime;

            case ProductType.Onion:
                return onionGrowthTime;

            default:
                return 10f;
        }
    }

    private IEnumerator Grow(float duration)
    {
        float remainingTime = duration;

        while (remainingTime > 0f)
        {
            wateringText.text =
                $"Growing: {Mathf.CeilToInt(remainingTime)}s";

            remainingTime -= Time.deltaTime;
            yield return null;
        }

        FinishGrowing();
    }

    private void FinishGrowing()
    {
        if (!PlantedCrop.HasValue)
            return;

        ProductType crop = PlantedCrop.Value;
        State = CropState.Ready;

        statusIndicator.SetActive(false);
        SetActive(grassVisual, false);

        switch (crop)
        {
            case ProductType.Carrot:
                SetActive(readyCarrot, true);
                break;

            case ProductType.Tomato:
                SetActive(readyTomato, true);
                break;

            case ProductType.Onion:
                SetActive(readyOnion, true);
                break;
        }

        Debug.Log($"{crop} is ready to harvest.");

        OnCropReady?.Invoke(this, crop);
    }

    private void Harvest()
    {
        if (State != CropState.Ready ||
            !PlantedCrop.HasValue ||
            playerInventory == null)
        {
            return;
        }

        ProductType crop = PlantedCrop.Value;

        if (!playerInventory.TryAdd(crop))
            return;

        SetActive(readyCarrot, false);
        SetActive(readyTomato, false);
        SetActive(readyOnion, false);

        PlantedCrop = null;
        State = CropState.Empty;

        Debug.Log($"{crop} harvested. Plot is ready for planting.");

        OnCropHarvested?.Invoke(this, crop);
    }

    private void SetActive(GameObject obj, bool active)
    {
        if (obj != null)
            obj.SetActive(active);
    }
}
