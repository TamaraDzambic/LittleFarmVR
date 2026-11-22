
using UnityEngine;
using UnityEngine.UI;

public class PlantingMenu : MonoBehaviour
{
    public static PlantingMenu Instance { get; private set; }

    [SerializeField] private GameObject plantingPanel;

    [Header("Crop buttons")]
    [SerializeField] private Button carrotButton;
    [SerializeField] private Button tomatoButton;
    [SerializeField] private Button onionButton;

    private CropPlot activePlot;

    private void Awake()
    {
        Instance = this;
        plantingPanel.SetActive(false);
    }

    private void Start()
    {
        carrotButton.onClick.AddListener(
            () => SelectCrop(ProductType.Carrot));

        tomatoButton.onClick.AddListener(
            () => SelectCrop(ProductType.Tomato));

        onionButton.onClick.AddListener(
            () => SelectCrop(ProductType.Onion));
    }

    public void OpenFor(CropPlot plot)
    {
        if (activePlot == plot)
            return;

        activePlot = plot;
        plantingPanel.SetActive(true);
    }

    public void CloseFor(CropPlot plot)
    {
        if (activePlot != plot)
            return;

        activePlot = null;
        plantingPanel.SetActive(false);
    }

    private void SelectCrop(ProductType crop)
    {
        if (activePlot != null)
            activePlot.Plant(crop);
    }
}
