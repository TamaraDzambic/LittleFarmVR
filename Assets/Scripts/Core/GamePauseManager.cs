
using System.Collections;
using TMPro;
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

    [Header("VR Recentering")]
    [SerializeField] private GameObject recenterCanvasVR;
    [SerializeField] private TMP_Text recenterCountdownText;

    [SerializeField, Min(1f)]
    private float recenterDelay = 3f;

    [SerializeField, Min(0f)]
    private float recenterResultDuration = 0.75f;

    private bool isPaused;
    private bool gameStarted;
    private bool reloadingScene;
    private bool tutorialActive;
    private bool recentering;

    private Coroutine recenterCoroutine;
    private GameModeManager.GameMode currentMode;

    private void Start()
    {
        Time.timeScale = 1f;

        if (recenterCanvasVR != null)
            recenterCanvasVR.SetActive(false);

        UpdatePauseUI();
    }

    public void OnGameStarted(GameModeManager.GameMode mode)
    {
        CancelRecentering();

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
            tutorialActive ||
            recentering)
        {
            return;
        }

        isPaused = true;
        Time.timeScale = 0f;

        if (farmModeController != null)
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
            tutorialActive ||
            recentering)
        {
            return;
        }

        isPaused = false;
        Time.timeScale = 1f;

        if (farmModeController != null)
            farmModeController.SetMovementPaused(false);

        UpdatePauseUI();

        Debug.Log("Game resumed.");
    }

    public void RecenterView()
    {
        if (!gameStarted ||
            !isPaused ||
            reloadingScene ||
            tutorialActive ||
            recentering ||
            currentMode != GameModeManager.GameMode.VR)
        {
            return;
        }

        if (farmModeController == null ||
            recenterCanvasVR == null ||
            recenterCountdownText == null)
        {
            Debug.LogError(
                "GamePauseManager: Missing recenter references."
            );
            return;
        }

        recentering = true;

        // Hide the pause menu during recentering.
        UpdatePauseUI();

        recenterCanvasVR.SetActive(true);

        recenterCoroutine = StartCoroutine(
            RecenterAfterDelay()
        );

        Debug.Log("VR recentering started.");
    }

    private IEnumerator RecenterAfterDelay()
    {
        float remaining = recenterDelay;

        while (remaining > 0f)
        {
            if (recenterCountdownText != null)
            {
                recenterCountdownText.text =
                    "Look straight ahead\n" +
                    "Recentering in " +
                    Mathf.CeilToInt(remaining) + "...";
            }

            remaining -= Time.unscaledDeltaTime;

            yield return null;
        }

        // Hide the instruction before recentering.
        recenterCanvasVR.SetActive(false);

        // Give Unity one frame to update the UI.
        yield return null;

        farmModeController.RecenterVRView();

        if (recenterResultDuration > 0f)
        {
            recenterCountdownText.text = "View recentered!";
            recenterCanvasVR.SetActive(true);

            yield return new WaitForSecondsRealtime(
                recenterResultDuration
            );
        }

        recenterCanvasVR.SetActive(false);

        recenterCoroutine = null;
        recentering = false;

        ResumeGame();
    }

    private void CancelRecentering()
    {
        if (recenterCoroutine != null)
        {
            StopCoroutine(recenterCoroutine);
            recenterCoroutine = null;
        }

        recentering = false;

        if (recenterCanvasVR != null)
            recenterCanvasVR.SetActive(false);
    }

    public void RestartGame()
    {
        if (reloadingScene ||
            tutorialActive ||
            recentering)
        {
            return;
        }

        GameModeManager.SetRestartMode(
            gameModeManager.SelectedMode
        );

        StartCoroutine(ReloadScene());
    }

    public void ExitToMenu()
    {
        if (reloadingScene ||
            tutorialActive ||
            recentering)
        {
            return;
        }

        GameModeManager.ClearRestartMode();

        StartCoroutine(ReloadScene());
    }

    // Closes the whole application.
    // Exit (ExitToMenu) only returns to the main menu.
    public void QuitGame()
    {
        if (reloadingScene)
            return;

        Debug.Log("Quitting application.");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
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

        CancelRecentering();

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

        bool showPhonePause =
            phone && !tutorialActive && !recentering;

        bool showVRPause =
            vr && !tutorialActive && !recentering;

        if (pauseButtonPhone != null)
        {
            pauseButtonPhone.SetActive(
                showPhonePause && !isPaused
            );
        }

        if (pausePanelPhone != null)
        {
            pausePanelPhone.SetActive(
                showPhonePause && isPaused
            );
        }

        if (pauseButtonVR != null)
        {
            pauseButtonVR.SetActive(
                showVRPause && !isPaused
            );
        }

        if (pausePanelVR != null)
        {
            pausePanelVR.SetActive(
                showVRPause && isPaused
            );
        }
    }

    private void OnDisable()
    {
        CancelRecentering();
    }
}
