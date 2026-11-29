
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

        Time.timeScale = 1f;
        UpdatePauseUI();
    }

    public void PauseGame()
    {
        if (!gameStarted || isPaused || reloadingScene)
            return;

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
        if (!gameStarted || !isPaused || reloadingScene)
            return;

        isPaused = false;
        Time.timeScale = 1f;

        farmModeController.SetMovementPaused(false);

        UpdatePauseUI();

        Debug.Log("Game resumed.");
    }

    public void RestartGame()
    {
        if (reloadingScene)
            return;

        GameModeManager.SetRestartMode(
            gameModeManager.SelectedMode
        );

        StartCoroutine(ReloadScene());
    }

    public void ExitToMenu()
    {
        if (reloadingScene)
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
        bool phone = gameStarted &&
            currentMode == GameModeManager.GameMode.Phone;

        bool vr = gameStarted &&
            currentMode == GameModeManager.GameMode.VR;

        if (pauseButtonPhone != null)
            pauseButtonPhone.SetActive(phone && !isPaused);

        if (pausePanelPhone != null)
            pausePanelPhone.SetActive(phone && isPaused);

        if (pauseButtonVR != null)
            pauseButtonVR.SetActive(vr && !isPaused);

        if (pausePanelVR != null)
            pausePanelVR.SetActive(vr && isPaused);
    }
}
