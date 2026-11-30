
using System.Collections;
using TMPro;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance { get; private set; }

    public enum TutorialStep
    {
        None,
        MovingToMarket,
        MarketIntroduction,
        MovingToChicken,
        FeedingChickens,
        WaitingForEggs,
        CollectingEgg,
        MovingToField,
        PlantingTomato,
        WateringTomato,
        WaitingForTomato,
        HarvestingTomato,
        MovingToMarketReturn,
        DeliveringOrder,
        Completed
    }

    [Header("Gameplay References")]
    [SerializeField] private OnRailsMovement onRailsMovement;
    [SerializeField] private FarmModeController farmModeController;
    [SerializeField] private GamePauseManager gamePauseManager;
    [SerializeField] private OrderManager orderManager;
    [SerializeField] private ChickenController chickenController;

    [Header("Tutorial Routes")]
    [SerializeField] private RailRoute startToMarket;
    [SerializeField] private RailRoute marketToChicken;
    [SerializeField] private RailRoute chickenToField;
    [SerializeField] private RailRoute fieldToMarket;

    [Header("Phone Tutorial UI")]
    [SerializeField] private GameObject tutorialCanvasPhone;
    [SerializeField] private TMP_Text titlePhone;
    [SerializeField] private TMP_Text descriptionPhone;

    [Header("VR Tutorial UI")]
    [SerializeField] private GameObject tutorialCanvasVR;
    [SerializeField] private TMP_Text titleVR;
    [SerializeField] private TMP_Text descriptionVR;

    [Header("VR Skip UI")]
    [SerializeField] private GameObject skipCanvasVR;

    [Header("Tutorial Timing")]
    [SerializeField, Min(0f)]
    private float marketIntroductionDuration = 5f;

    [SerializeField, Min(0f)]
    private float tutorialCompleteDisplayTime = 3f;

    public bool IsActive { get; private set; }

    public TutorialStep CurrentStep { get; private set; }
        = TutorialStep.None;

    public bool IsMovingOnRails =>
        IsActive &&
        onRailsMovement != null &&
        onRailsMovement.IsMoving;

    private Coroutine tutorialCoroutine;
    private CropPlot tutorialTomatoPlot;

    private bool tutorialOrderCompleted;
    private bool completionShowing;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError(
                "Multiple TutorialManager instances found."
            );

            enabled = false;
            return;
        }

        Instance = this;
        SetTutorialUI(false, false);
    }

    private void OnEnable()
    {
        if (chickenController != null)
        {
            chickenController.OnFed += HandleChickenFed;
            chickenController.OnEggsReady += HandleEggsReady;
            chickenController.OnEggsCollected += HandleEggsCollected;
        }

        if (orderManager != null)
        {
            orderManager.OnOrderCompleted += HandleOrderCompleted;
        }

        CropPlot.OnCropPlanted += HandleCropPlanted;
        CropPlot.OnCropWatered += HandleCropWatered;
        CropPlot.OnCropReady += HandleCropReady;
        CropPlot.OnCropHarvested += HandleCropHarvested;
    }

    private void OnDisable()
    {
        if (chickenController != null)
        {
            chickenController.OnFed -= HandleChickenFed;
            chickenController.OnEggsReady -= HandleEggsReady;
            chickenController.OnEggsCollected -= HandleEggsCollected;
        }

        if (orderManager != null)
        {
            orderManager.OnOrderCompleted -= HandleOrderCompleted;
        }

        CropPlot.OnCropPlanted -= HandleCropPlanted;
        CropPlot.OnCropWatered -= HandleCropWatered;
        CropPlot.OnCropReady -= HandleCropReady;
        CropPlot.OnCropHarvested -= HandleCropHarvested;
    }

    public void BeginTutorial(GameModeManager.GameMode mode)
    {
        if (IsActive)
            return;

        if (onRailsMovement == null ||
            farmModeController == null ||
            orderManager == null ||
            chickenController == null ||
            startToMarket == null ||
            marketToChicken == null ||
            chickenToField == null ||
            fieldToMarket == null)
        {
            Debug.LogError(
                "TutorialManager: Missing gameplay or route references."
            );
            return;
        }

        IsActive = true;
        CurrentStep = TutorialStep.MovingToMarket;

        tutorialTomatoPlot = null;
        tutorialOrderCompleted = false;
        completionShowing = false;

        orderManager.BeginTutorialMode();

        if (gamePauseManager != null)
            gamePauseManager.SetTutorialActive(true);

        bool isVR = mode == GameModeManager.GameMode.VR;

        SetTutorialUI(!isVR, isVR);

        SetInstructions(
            TutorialText.IntroTitle,
            TutorialText.IntroDescription
        );

        SetManualMovement(false);

        onRailsMovement.MoveAlongPath(
            startToMarket.GetWaypoints(),
            OnArrivedAtMarket
        );

        Debug.Log("Tutorial started.");
    }

    private void OnArrivedAtMarket()
    {
        if (!IsActive ||
            CurrentStep != TutorialStep.MovingToMarket)
        {
            return;
        }

        CurrentStep = TutorialStep.MarketIntroduction;

        // Fixed tutorial order:
        // Order #0 - Egg x1 + Tomato x1.
        orderManager.CreateTutorialOrder();

        SetInstructions(
            TutorialText.MarketTitle,
            TutorialText.MarketDescription
        );

        Debug.Log("Tutorial: Order #0 created.");

        tutorialCoroutine = StartCoroutine(
            ContinueToChicken()
        );
    }

    private IEnumerator ContinueToChicken()
    {
        yield return new WaitForSeconds(
            marketIntroductionDuration
        );

        tutorialCoroutine = null;

        if (!IsActive ||
            CurrentStep != TutorialStep.MarketIntroduction)
        {
            yield break;
        }

        CurrentStep = TutorialStep.MovingToChicken;

        SetInstructions(
            TutorialText.MovingToChickenTitle,
            TutorialText.MovingToChickenDescription
        );

        SetManualMovement(false);

        onRailsMovement.MoveAlongPath(
            marketToChicken.GetWaypoints(),
            OnArrivedAtChickenZone
        );
    }

    private void OnArrivedAtChickenZone()
    {
        if (!IsActive ||
            CurrentStep != TutorialStep.MovingToChicken)
        {
            return;
        }

        CurrentStep = TutorialStep.FeedingChickens;

        SetManualMovement(true);

        SetInstructions(
            TutorialText.FeedChickensTitle,
            TutorialText.FeedChickensDescription
        );

        Debug.Log(
            "Tutorial: Waiting for chicken feeding."
        );
    }

    private void HandleChickenFed()
    {
        if (!IsActive ||
            CurrentStep != TutorialStep.FeedingChickens)
        {
            return;
        }

        CurrentStep = TutorialStep.WaitingForEggs;

        SetInstructions(
            TutorialText.WaitForEggsTitle,
            TutorialText.WaitForEggsDescription
        );

        Debug.Log("Tutorial: Chickens fed.");
    }

    private void HandleEggsReady()
    {
        if (!IsActive ||
            CurrentStep != TutorialStep.WaitingForEggs)
        {
            return;
        }

        CurrentStep = TutorialStep.CollectingEgg;

        SetInstructions(
            TutorialText.CollectEggTitle,
            TutorialText.CollectEggDescription
        );

        Debug.Log("Tutorial: Eggs ready.");
    }

    private void HandleEggsCollected()
    {
        if (!IsActive ||
            CurrentStep != TutorialStep.CollectingEgg)
        {
            return;
        }

        CurrentStep = TutorialStep.MovingToField;

        SetInstructions(
            TutorialText.MovingToFieldTitle,
            TutorialText.MovingToFieldDescription
        );

        SetManualMovement(false);

        onRailsMovement.MoveAlongPath(
            chickenToField.GetWaypoints(),
            OnArrivedAtField
        );

        Debug.Log(
            "Tutorial: Egg collected. Moving to field."
        );
    }

    private void OnArrivedAtField()
    {
        if (!IsActive ||
            CurrentStep != TutorialStep.MovingToField)
        {
            return;
        }

        CurrentStep = TutorialStep.PlantingTomato;

        SetManualMovement(true);

        SetInstructions(
            TutorialText.PlantTomatoTitle,
            TutorialText.PlantTomatoDescription
        );

        Debug.Log(
            "Tutorial: Waiting for tomato planting."
        );
    }

    private void HandleCropPlanted(
        CropPlot plot,
        ProductType crop)
    {
        if (!IsActive ||
            CurrentStep != TutorialStep.PlantingTomato ||
            crop != ProductType.Tomato)
        {
            return;
        }

        tutorialTomatoPlot = plot;
        CurrentStep = TutorialStep.WateringTomato;

        SetInstructions(
            TutorialText.WaterTomatoTitle,
            TutorialText.WaterTomatoDescription
        );

        Debug.Log("Tutorial: Tomato planted.");
    }

    private void HandleCropWatered(
        CropPlot plot,
        ProductType crop)
    {
        if (!IsActive ||
            CurrentStep != TutorialStep.WateringTomato ||
            plot != tutorialTomatoPlot ||
            crop != ProductType.Tomato)
        {
            return;
        }

        CurrentStep = TutorialStep.WaitingForTomato;

        SetInstructions(
            TutorialText.WaitForTomatoTitle,
            TutorialText.WaitForTomatoDescription
        );

        Debug.Log("Tutorial: Tomato watered.");
    }

    private void HandleCropReady(
        CropPlot plot,
        ProductType crop)
    {
        if (!IsActive ||
            CurrentStep != TutorialStep.WaitingForTomato ||
            plot != tutorialTomatoPlot ||
            crop != ProductType.Tomato)
        {
            return;
        }

        CurrentStep = TutorialStep.HarvestingTomato;

        SetInstructions(
            TutorialText.HarvestTomatoTitle,
            TutorialText.HarvestTomatoDescription
        );

        Debug.Log("Tutorial: Tomato ready.");
    }

    private void HandleCropHarvested(
        CropPlot plot,
        ProductType crop)
    {
        if (!IsActive ||
            CurrentStep != TutorialStep.HarvestingTomato ||
            plot != tutorialTomatoPlot ||
            crop != ProductType.Tomato)
        {
            return;
        }

        Transform[] route = fieldToMarket.GetWaypoints();

        if (route == null ||
            route.Length != 2 ||
            route[0] == null ||
            route[1] == null)
        {
            Debug.LogError(
                "Tutorial: FieldToMarket must contain " +
                "Point06_ReturnTurn and Point03_Market."
            );
            return;
        }

        CurrentStep = TutorialStep.MovingToMarketReturn;

        SetInstructions(
            TutorialText.ReturnToMarketTitle,
            TutorialText.ReturnToMarketDescription
        );

        SetManualMovement(false);

        // First segment:
        // Field -> Point06_ReturnTurn.
        onRailsMovement.MoveAlongPath(
            new Transform[] { route[0] },
            OnArrivedAtReturnTurn
        );

        Debug.Log(
            "Tutorial: Tomato harvested. Returning to market."
        );
    }

    private void OnArrivedAtReturnTurn()
    {
        if (!IsActive ||
            CurrentStep != TutorialStep.MovingToMarketReturn)
        {
            return;
        }

        SetInstructions(
            TutorialText.StorageTitle,
            TutorialText.StorageDescription
        );

        Transform[] route = fieldToMarket.GetWaypoints();

        if (route == null ||
            route.Length != 2 ||
            route[1] == null)
        {
            Debug.LogError(
                "Tutorial: Point03_Market is missing."
            );
            return;
        }

        // Second segment:
        // Point06_ReturnTurn -> Point03_Market.
        onRailsMovement.MoveAlongPath(
            new Transform[] { route[1] },
            OnArrivedAtMarketReturn
        );

        Debug.Log(
            "Tutorial: Passed Point06_ReturnTurn."
        );
    }

    private void OnArrivedAtMarketReturn()
    {
        if (!IsActive ||
            CurrentStep != TutorialStep.MovingToMarketReturn)
        {
            return;
        }

        CurrentStep = TutorialStep.DeliveringOrder;

        Debug.Log(
            "Tutorial: Returned to market."
        );

        if (tutorialOrderCompleted)
        {
            ShowTutorialCompletion();
        }
        else
        {
            // The player can move to the market trigger
            // if the products were not deposited automatically.
            SetManualMovement(true);

            Debug.Log(
                "Tutorial: Waiting for Order #0 delivery."
            );
        }
    }

    private void HandleOrderCompleted(CustomerOrder order)
    {
        if (!IsActive ||
            order == null ||
            order.Number != 0)
        {
            return;
        }

        tutorialOrderCompleted = true;

        Debug.Log(
            "Tutorial: Order #0 completed."
        );

        // If completion happened during the return route,
        // wait until the player reaches the market.
        if (CurrentStep == TutorialStep.DeliveringOrder)
        {
            ShowTutorialCompletion();
        }
    }

    private void ShowTutorialCompletion()
    {
        if (!IsActive || completionShowing)
            return;

        completionShowing = true;
        CurrentStep = TutorialStep.Completed;

        SetInstructions(
            TutorialText.CompleteTitle,
            TutorialText.CompleteDescription
        );

        // Keep the player at the market while the
        // final tutorial message is displayed.
        SetManualMovement(false);

        tutorialCoroutine = StartCoroutine(
            CompleteTutorialAfterDelay()
        );

        Debug.Log(
            "Tutorial: Showing completion message."
        );
    }

    private IEnumerator CompleteTutorialAfterDelay()
    {
        yield return new WaitForSeconds(
            tutorialCompleteDisplayTime
        );

        tutorialCoroutine = null;

        FinishTutorial();
    }

    private void SetManualMovement(bool enabled)
    {
        if (farmModeController != null)
        {
            farmModeController.SetTutorialRailMovement(!enabled);
        }
    }

    private void SetInstructions(
        string title,
        string description)
    {
        if (titlePhone != null)
            titlePhone.text = title;

        if (descriptionPhone != null)
            descriptionPhone.text = description;

        if (titleVR != null)
            titleVR.text = title;

        if (descriptionVR != null)
            descriptionVR.text = description;
    }

    private void SetTutorialUI(bool phone, bool vr)
    {
        if (tutorialCanvasPhone != null)
            tutorialCanvasPhone.SetActive(phone);

        if (tutorialCanvasVR != null)
            tutorialCanvasVR.SetActive(vr);

        if (skipCanvasVR != null)
            skipCanvasVR.SetActive(vr);
    }

    public void SkipTutorial()
    {
        if (!IsActive)
            return;

        Debug.Log("Tutorial skipped.");

        FinishTutorial();
    }

    private void FinishTutorial()
    {
        if (!IsActive)
            return;

        IsActive = false;
        CurrentStep = TutorialStep.Completed;

        if (tutorialCoroutine != null)
        {
            StopCoroutine(tutorialCoroutine);
            tutorialCoroutine = null;
        }

        if (onRailsMovement != null)
            onRailsMovement.StopMovement();

        tutorialTomatoPlot = null;
        tutorialOrderCompleted = false;
        completionShowing = false;

        SetTutorialUI(false, false);

        // Restore free movement and joystick.
        SetManualMovement(true);

        if (gamePauseManager != null)
            gamePauseManager.SetTutorialActive(false);

        // This also cancels an unfinished Order #0
        // when the player presses Skip.
        if (orderManager != null)
            orderManager.StartFreePlay();

        Debug.Log(
            "Tutorial ended. Free play enabled."
        );
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}