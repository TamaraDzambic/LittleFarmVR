
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GamePauseManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameModeManager gameModeManager;
    [SerializeField] private FarmModeController farmModeController;

    [Header("Phone Pause UI")]
    [SerializeField] private GameObject pauseButtonPhone;
    [SerializeField] private GameObject pausePanelPhone;

    [Header("VR Pause UI")]
    [SerializeField] private GameObject pauseButtonVR;
    [SerializeField] private GameObject pausePanelVR;

    [Header("VR Menu Placement")]
    [SerializeField] private Transform vrCamera;
    [SerializeField, Min(0.5f)]
    private float vrMenuDistance = 2f;

    private bool isPaused;
    private bool gameStarted;
    private bool reloadingScene;
    private bool tutorialActive;

    private GameModeManager.GameMode currentMode;

    private void Start()
    {
        Time.timeScale = 1f;
        UpdatePauseUI();
    }

    public void OnGameStarted(GameModeManager.GameMode mode)
    {
        currentMode = mode;
        gameStarted = true;
        isPaused = false;
        tutorialActive = false;

        Time.timeScale = 1f;
        UpdatePauseUI();
    }

    public void SetTutorialActive(bool active)
    {
        tutorialActive = active;
        UpdatePauseUI();
    }

    public void PauseGame()
    {
        if (!gameStarted ||
            isPaused ||
            reloadingScene ||
            tutorialActive)
        {
            return;
        }

        isPaused = true;
        Time.timeScale = 0f;

        farmModeController.SetMovementPaused(true);

        if (currentMode == GameModeManager.GameMode.VR)
            PositionVRPauseMenu();

        UpdatePauseUI();

        Debug.Log("Game paused.");
    }

    public void ResumeGame()
    {
        if (!gameStarted ||
            !isPaused ||
            reloadingScene ||
            tutorialActive)
        {
            return;
        }

        isPaused = false;
        Time.timeScale = 1f;

        farmModeController.SetMovementPaused(false);

        UpdatePauseUI();

        Debug.Log("Game resumed.");
    }

    public void RestartGame()
    {
        if (reloadingScene || tutorialActive)
            return;

        GameModeManager.SetRestartMode(
            gameModeManager.SelectedMode
        );

        StartCoroutine(ReloadScene());
    }

    public void ExitToMenu()
    {
        if (reloadingScene || tutorialActive)
            return;

        GameModeManager.ClearRestartMode();

        StartCoroutine(ReloadScene());
    }

    private void PositionVRPauseMenu()
    {
        if (vrCamera == null || pausePanelVR == null)
            return;

        Vector3 forward = vrCamera.forward;
        forward.y = 0f;

        if (forward.sqrMagnitude < 0.001f)
            forward = Vector3.forward;

        forward.Normalize();

        Transform menuTransform = pausePanelVR.transform;

        menuTransform.position = new Vector3(
            vrCamera.position.x + forward.x * vrMenuDistance,
            2f,
            vrCamera.position.z + forward.z * vrMenuDistance
        );

        menuTransform.rotation =
            Quaternion.LookRotation(forward, Vector3.up);
    }

    private IEnumerator ReloadScene()
    {
        reloadingScene = true;
        Time.timeScale = 1f;

        if (farmModeController != null)
        {
            yield return StartCoroutine(
                farmModeController.PrepareForSceneReload()
            );
        }

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    private void UpdatePauseUI()
    {
        bool phone =
            gameStarted &&
            currentMode == GameModeManager.GameMode.Phone;

        bool vr =
            gameStarted &&
            currentMode == GameModeManager.GameMode.VR;

        bool showPhonePause = phone && !tutorialActive;
        bool showVRPause = vr && !tutorialActive;

        if (pauseButtonPhone != null)
            pauseButtonPhone.SetActive(
                showPhonePause && !isPaused
            );

        if (pausePanelPhone != null)
            pausePanelPhone.SetActive(
                showPhonePause && isPaused
            );

        if (pauseButtonVR != null)
            pauseButtonVR.SetActive(
                showVRPause && !isPaused
            );

        if (pausePanelVR != null)
            pausePanelVR.SetActive(
                showVRPause && isPaused
            );
    }
}
