
using System.Collections;
using TMPro;
using UnityEngine;

public enum CropType
{
    Carrot,
    Tomato,
    Onion
}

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
    public CropType? PlantedCrop { get; private set; }

    private ToolManager playerTools;
private CropInventory playerInventory;
    private bool playerInside;

    private void Start()
    {
        statusIndicator.SetActive(false);

        if (grassVisual != null)
            grassVisual.SetActive(false);

        if (readyCarrot != null)
            readyCarrot.SetActive(false);

        if (readyTomato != null)
            readyTomato.SetActive(false);

        if (readyOnion != null)
            readyOnion.SetActive(false);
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
        ToolManager tools = other.GetComponentInParent<ToolManager>();

        if (tools == null || tools != playerTools)
            return;

        playerInside = false;
        playerTools = null;

        PlantingMenu.Instance?.CloseFor(this);
    }

    
private void CheckPlayer(Collider other)
{
    ToolManager tools = other.GetComponentInParent<ToolManager>();

    if (tools == null)
        return;

    playerTools = tools;
    playerInventory = tools.GetComponent<CropInventory>();
    playerInside = true;

    if (State == CropState.Empty)
    {
        TryOpenPlantingMenu();
    }
    else if (State == CropState.Planted &&
             playerTools.CurrentTool == ToolType.WateringCan)
    {
        Water();
    }
    else if (State == CropState.Ready &&
             playerTools.CurrentTool == ToolType.Sickle)
    {
        Harvest();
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

    public void Plant(CropType crop)
    {
        if (State != CropState.Empty ||
            !playerInside ||
            playerTools == null ||
            playerTools.CurrentTool != ToolType.SeedBag)
        {
            return;
        }

        PlantedCrop = crop;
        State = CropState.Planted;

        // Show seedlings immediately after planting.
        if (grassVisual != null)
            grassVisual.SetActive(true);

        statusIndicator.SetActive(true);

        carrotIcon.SetActive(crop == CropType.Carrot);
        tomatoIcon.SetActive(crop == CropType.Tomato);
        onionIcon.SetActive(crop == CropType.Onion);

        wateringText.text = "Need watering";

        PlantingMenu.Instance?.CloseFor(this);

        Debug.Log($"{crop} planted.");
    }

    private void Water()
    {
        if (State != CropState.Planted || !PlantedCrop.HasValue)
            return;

        State = CropState.Growing;

        // Keep seedlings visible while the crop is growing.
        carrotIcon.SetActive(false);
        tomatoIcon.SetActive(false);
        onionIcon.SetActive(false);

        float growthTime = GetGrowthTime(PlantedCrop.Value);
        StartCoroutine(Grow(growthTime));

        Debug.Log($"{PlantedCrop.Value} watered.");
    }

    private float GetGrowthTime(CropType crop)
    {
        switch (crop)
        {
            case CropType.Carrot:
                return carrotGrowthTime;

            case CropType.Tomato:
                return tomatoGrowthTime;

            case CropType.Onion:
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
        State = CropState.Ready;

        statusIndicator.SetActive(false);

        if (grassVisual != null)
            grassVisual.SetActive(false);

        switch (PlantedCrop.Value)
        {
            case CropType.Carrot:
                if (readyCarrot != null)
                    readyCarrot.SetActive(true);
                break;

            case CropType.Tomato:
                if (readyTomato != null)
                    readyTomato.SetActive(true);
                break;

            case CropType.Onion:
                if (readyOnion != null)
                    readyOnion.SetActive(true);
                break;
        }

        Debug.Log($"{PlantedCrop.Value} is ready to harvest.");
    }


private void Harvest()
{
    if (State != CropState.Ready ||
        !PlantedCrop.HasValue ||
        playerInventory == null)
    {
        return;
    }

    // All vegetables on this plot count as one crate.
    if (!playerInventory.TryAdd(PlantedCrop.Value))
        return;

    if (readyCarrot != null)
        readyCarrot.SetActive(false);

    if (readyTomato != null)
        readyTomato.SetActive(false);

    if (readyOnion != null)
        readyOnion.SetActive(false);

    // The plot can be planted again after harvesting.
    PlantedCrop = null;
    State = CropState.Empty;

    Debug.Log("Crop harvested. Plot is ready for planting.");
}

}
