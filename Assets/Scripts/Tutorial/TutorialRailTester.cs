
using UnityEngine;

public class TutorialRailTester : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameModeManager gameModeManager;
    [SerializeField] private FarmModeController farmModeController;
    [SerializeField] private OnRailsMovement onRailsMovement;

    [Header("Routes")]
    [SerializeField] private RailRoute startToMarket;
    [SerializeField] private RailRoute marketToChicken;
    [SerializeField] private RailRoute chickenToField;
    [SerializeField] private RailRoute fieldToMarket;

    private int nextRouteIndex = 0;

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.T))
            return;

        if (gameModeManager == null ||
            !gameModeManager.IsGameStarted ||
            onRailsMovement == null ||
            onRailsMovement.IsMoving ||
            Time.timeScale == 0f)
        {
            return;
        }

        RailRoute route = GetNextRoute();

        if (route == null)
        {
            Debug.LogWarning(
                "TutorialRailTester: Route is not assigned."
            );
            return;
        }

        Debug.Log($"Starting route: {route.name}");

        onRailsMovement.MoveAlongPath(
            route.GetWaypoints(),
            OnRouteCompleted
        );

        nextRouteIndex++;

        if (nextRouteIndex > 3)
            nextRouteIndex = 0;
    }

    private RailRoute GetNextRoute()
    {
        switch (nextRouteIndex)
        {
            case 0:
                return startToMarket;

            case 1:
                return marketToChicken;

            case 2:
                return chickenToField;

            case 3:
                return fieldToMarket;

            default:
                return null;
        }
    }

    private void OnRouteCompleted()
    {
        Debug.Log("Player arrived at the station.");

        // Restore manual controls only for this temporary test.
        if (farmModeController != null)
            farmModeController.SetMovementPaused(false);
    }
}
