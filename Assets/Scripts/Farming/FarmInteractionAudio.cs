
using UnityEngine;

public class FarmInteractionAudio : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ChickenController chickenController;

    private void OnEnable()
    {
        // CropPlot events are static and shared by all plots.
        CropPlot.OnCropPlanted += HandleCropPlanted;
        CropPlot.OnCropWatered += HandleCropWatered;
        CropPlot.OnCropHarvested += HandleCropHarvested;

        if (chickenController != null)
        {
            chickenController.OnFed += HandleChickenFed;
            chickenController.OnEggsCollected += HandleEggsCollected;
        }
    }

    private void OnDisable()
    {
        CropPlot.OnCropPlanted -= HandleCropPlanted;
        CropPlot.OnCropWatered -= HandleCropWatered;
        CropPlot.OnCropHarvested -= HandleCropHarvested;

        if (chickenController != null)
        {
            chickenController.OnFed -= HandleChickenFed;
            chickenController.OnEggsCollected -= HandleEggsCollected;
        }
    }

    private void HandleChickenFed()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayFeeding();
    }

    private void HandleEggsCollected()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayEggCollection();
    }

    private void HandleCropPlanted(
        CropPlot plot,
        ProductType crop)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayPlanting();
    }

    private void HandleCropWatered(
        CropPlot plot,
        ProductType crop)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayWatering();
    }

    private void HandleCropHarvested(
        CropPlot plot,
        ProductType crop)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayItemPickup();
    }
}