
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GameModeManager : MonoBehaviour
{
    public enum GameMode
    {
        VR,
        Phone
    }

    [Header("Menu")]
    [SerializeField] private GameObject mainMenuPanel;

    [Header("Buttons")]
    [SerializeField] private Button vrModeButton;
    [SerializeField] private Button phoneModeButton;
    [SerializeField] private Button startButton;

    [Header("Selection Outlines")]
    [SerializeField] private Outline vrOutline;
    [SerializeField] private Outline phoneOutline;

    [Header("References")]
    [SerializeField] private FarmModeController farmModeController;
    [SerializeField] private GamePauseManager gamePauseManager;

    [Header("Tutorial")]
    [SerializeField] private TutorialManager tutorialManager;

    [Header("VR Safety")]
    [SerializeField] private VRSafetyScreen vrSafetyScreen;

    private static bool restartRequested;
    private static GameMode restartMode;

    public GameMode SelectedMode { get; private set; } = GameMode.Phone;
    public bool IsGameStarted { get; private set; }

    public static void SetRestartMode(GameMode mode)
    {
        restartMode = mode;
        restartRequested = true;
    }

    public static void ClearRestartMode()
    {
        restartRequested = false;
    }

    private IEnumerator Start()
    {
        vrModeButton.onClick.AddListener(
            () => SelectMode(GameMode.VR)
        );

        phoneModeButton.onClick.AddListener(
            () => SelectMode(GameMode.Phone)
        );

        startButton.onClick.AddListener(StartGame);

        SelectMode(GameMode.Phone);

        if (restartRequested)
        {
            GameMode mode = restartMode;
            restartRequested = false;

            yield return null;

            SelectMode(mode);

            // Restart keeps the selected mode and skips the
            // safety screen, which was already confirmed.
            BeginGame();
        }
    }

    private void SelectMode(GameMode mode)
    {
        if (IsGameStarted)
            return;

        SelectedMode = mode;

        vrOutline.enabled = mode == GameMode.VR;
        phoneOutline.enabled = mode == GameMode.Phone;

        Debug.Log($"Selected mode: {mode}");
    }

    private void StartGame()
    {
        if (IsGameStarted)
            return;

        // VR: show the safety guidelines and the headset
        // countdown before Cardboard XR is started.
        if (SelectedMode == GameMode.VR && vrSafetyScreen != null)
        {
            if (vrSafetyScreen.IsOpen)
                return;

            vrSafetyScreen.Show(BeginGame);
            return;
        }

        BeginGame();
    }

    private void BeginGame()
    {
        if (IsGameStarted)
            return;

        IsGameStarted = true;

        if (SelectedMode == GameMode.VR)
        {
            // The tutorial starts only after XR started successfully.
            farmModeController.StartVRMode(
                OnGameplayReady,
                OnVRStartFailed
            );
        }
        else
        {
            farmModeController.StartPhoneMode();
            OnGameplayReady();
        }
    }

    private void OnVRStartFailed()
    {
        // Let the player choose again instead of leaving
        // the menu without a response.
        IsGameStarted = false;

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);
    }

    private void OnGameplayReady()
    {
        // Start music and farm ambience only when gameplay begins.
        if (AudioManager.Instance != null)
            AudioManager.Instance.StartBackgroundAudio();

        if (gamePauseManager != null)
            gamePauseManager.OnGameStarted(SelectedMode);

        if (tutorialManager != null)
            tutorialManager.BeginTutorial(SelectedMode);
    }
}
