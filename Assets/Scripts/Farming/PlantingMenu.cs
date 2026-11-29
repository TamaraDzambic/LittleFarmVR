aj sredi ceo 
using UnityEngine;

public class PlantingMenu : MonoBehaviour
{
    public static PlantingMenu Instance { get; private set; }

    [Header("Phone UI")]
    [SerializeField] private GameObject plantingPanelPhone;

    [Header("VR UI")]
    [SerializeField] private GameObject plantingCanvasVR;
    [SerializeField] private Transform vrCamera;
    [SerializeField, Min(0.5f)] private float vrMenuDistance = 3.5f;

    [Header("Game mode")]
    [SerializeField] private GameModeManager gameModeManager;
    [SerializeField] private FarmModeController farmModeController;

    private CropPlot activePlot;
    private bool movementPausedByMenu;

    private bool IsVRMode =>
        gameModeManager != null &&
        gameModeManager.SelectedMode == GameModeManager.GameMode.VR;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError("Multiple PlantingMenu instances found.");
            enabled = false;
            return;
        }

        Instance = this;

        plantingPanelPhone.SetActive(false);
        plantingCanvasVR.SetActive(false);
    }

    public void OpenFor(CropPlot plot)
    {
        if (plot == null || activePlot == plot)
            return;

        activePlot = plot;

        if (IsVRMode)
        {
            plantingPanelPhone.SetActive(false);

            PositionVRMenu();
            plantingCanvasVR.SetActive(true);

            if (farmModeController != null)
            {
                farmModeController.SetMovementPaused(true);
                movementPausedByMenu = true;
            }
        }
        else
        {
            plantingCanvasVR.SetActive(false);
            plantingPanelPhone.SetActive(true);
        }
    }

    public void CloseFor(CropPlot plot)
    {
        if (activePlot != plot)
            return;

        activePlot = null;

        plantingPanelPhone.SetActive(false);
        plantingCanvasVR.SetActive(false);

        RestoreMovement();
    }

    public void PlantCarrot()
    {
        SelectCrop(ProductType.Carrot);
    }

    public void PlantTomato()
    {
        SelectCrop(ProductType.Tomato);
    }

    public void PlantOnion()
    {
        SelectCrop(ProductType.Onion);
    }

    private void SelectCrop(ProductType crop)
    {
        if (activePlot == null)
            return;

        activePlot.Plant(crop);
    }

    private void PositionVRMenu()
    {
        if (vrCamera == null || plantingCanvasVR == null)
            return;

        Vector3 forward = vrCamera.forward;
        forward.y = 0f;

        if (forward.sqrMagnitude < 0.001f)
            forward = Vector3.forward;

        forward.Normalize();

        Transform menuTransform = plantingCanvasVR.transform;

        menuTransform.position =
            vrCamera.position + forward * vrMenuDistance;

        menuTransform.rotation =
            Quaternion.LookRotation(forward, Vector3.up);
    }

    private void RestoreMovement()
    {
        if (!movementPausedByMenu)
            return;

        movementPausedByMenu = false;

        if (farmModeController != null)
            farmModeController.SetMovementPaused(false);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}