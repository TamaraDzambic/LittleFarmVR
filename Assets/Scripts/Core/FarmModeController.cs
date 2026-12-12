
using System.Collections;
using UnityEngine;
using UnityEngine.XR.Management;
using Google.XR.Cardboard;

public class FarmModeController : MonoBehaviour
{
    [Header("Player controls")]
    [SerializeField] private MonoBehaviour lookToWalk;
    [SerializeField] private PhoneMovement phoneMovement;
    [SerializeField] private GameObject phoneControlsCanvas;

    [Header("Camera controls")]
    [SerializeField] private PhoneLook phoneLook;
    [SerializeField] private CameraController cameraController;
    [SerializeField] private GameObject reticleObject;

    [Header("Menu")]
    [SerializeField] private GameObject mainMenuPanel;

    [Header("Phone HUD")]
    [SerializeField] private GameObject pauseCanvasPhone;
    [SerializeField] private GameObject inventoryCanvasPhone;
    [SerializeField] private GameObject orderCanvasPhone;

    [Header("VR HUD")]
    [SerializeField] private GameObject pauseCanvasVR;
    [SerializeField] private GameObject inventoryCanvasVR;
    [SerializeField] private GameObject orderCanvasVR;

    private bool vrActive;
    private bool startingVR;
    private bool isVRMode;
    private bool tutorialRailActive;

    private void Start()
    {
        lookToWalk.enabled = false;
        phoneMovement.enabled = false;

        phoneLook.enabled = false;
        cameraController.enabled = false;

        phoneControlsCanvas.SetActive(false);
        reticleObject.SetActive(false);

        SetHUDVisibility(false, false);
    }

    private void SetHUDVisibility(bool phone, bool vr)
    {
        if (pauseCanvasPhone != null)
            pauseCanvasPhone.SetActive(phone);

        if (inventoryCanvasPhone != null)
            inventoryCanvasPhone.SetActive(phone);

        if (orderCanvasPhone != null)
            orderCanvasPhone.SetActive(phone);

        if (pauseCanvasVR != null)
            pauseCanvasVR.SetActive(vr);

        if (inventoryCanvasVR != null)
            inventoryCanvasVR.SetActive(vr);

        if (orderCanvasVR != null)
            orderCanvasVR.SetActive(vr);
    }

    public void StartPhoneMode()
    {
        if (startingVR)
            return;

        if (vrActive)
            StopVR();

        isVRMode = false;
        tutorialRailActive = false;

        lookToWalk.enabled = false;
        phoneMovement.enabled = true;

        phoneLook.enabled = true;
        cameraController.enabled = false;

        phoneControlsCanvas.SetActive(true);
        reticleObject.SetActive(false);
        mainMenuPanel.SetActive(false);

        SetHUDVisibility(true, false);

        Debug.Log("Phone mode started.");
    }

    // onStarted is invoked after Cardboard XR started successfully,
    // onFailed if XR initialization failed.
    public void StartVRMode(
        System.Action onStarted = null,
        System.Action onFailed = null)
    {
        if (startingVR || vrActive)
            return;

        isVRMode = true;
        tutorialRailActive = false;

#if UNITY_ANDROID && !UNITY_EDITOR
        StartCoroutine(EnableVR(onStarted, onFailed));
#else
        // Simulate VR movement in Unity Editor.
        lookToWalk.enabled = true;
        phoneMovement.enabled = false;

        phoneLook.enabled = false;
        cameraController.enabled = true;

        phoneControlsCanvas.SetActive(false);
        reticleObject.SetActive(true);
        mainMenuPanel.SetActive(false);

        SetHUDVisibility(false, true);

        Debug.Log("VR simulation started in Unity Editor.");

        onStarted?.Invoke();
#endif
    }

    // Used by Pause and other gameplay menus.
    public void SetMovementPaused(bool paused)
    {
        if (paused)
        {
            lookToWalk.enabled = false;
            phoneMovement.enabled = false;
            phoneLook.enabled = false;
            return;
        }

        if (tutorialRailActive)
        {
            ApplyTutorialRailControls();
            return;
        }

        if (isVRMode)
        {
            lookToWalk.enabled = true;
            phoneMovement.enabled = false;
            phoneLook.enabled = false;
        }
        else
        {
            lookToWalk.enabled = false;
            phoneMovement.enabled = true;
            phoneLook.enabled = true;
        }
    }

    // Used by TutorialManager.
    public void SetTutorialRailMovement(bool onRails)
    {
        tutorialRailActive = onRails;

        if (onRails)
            ApplyTutorialRailControls();
        else
            RestoreManualControls();
    }

    private void ApplyTutorialRailControls()
    {
        // Automatic movement is handled by OnRailsMovement.
        lookToWalk.enabled = false;
        phoneMovement.enabled = false;

        // Keep camera rotation available in Phone mode.
        phoneLook.enabled = !isVRMode;

        phoneControlsCanvas.SetActive(false);
    }

    private void RestoreManualControls()
    {
        if (isVRMode)
        {
            lookToWalk.enabled = true;
            phoneMovement.enabled = false;
            phoneLook.enabled = false;

            phoneControlsCanvas.SetActive(false);
        }
        else
        {
            lookToWalk.enabled = false;
            phoneMovement.enabled = true;
            phoneLook.enabled = true;

            phoneControlsCanvas.SetActive(true);
        }
    }

    public void RecenterVRView()
    {
        if (!isVRMode)
        {
            Debug.LogWarning(
                "Recentering is only available in VR mode."
            );
            return;
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        if (!vrActive)
        {
            Debug.LogWarning(
                "Cannot recenter: Cardboard XR is not active."
            );
            return;
        }

        // Recenter Cardboard head tracking.
        // Do not rotate the Main Camera manually.
        Api.Recenter();

        Debug.Log("Cardboard VR view recentered.");
#else
        Debug.Log(
            "Recenter requested. Actual Cardboard recentering " +
            "must be tested on an Android VR build."
        );
#endif
    }

#if UNITY_ANDROID && !UNITY_EDITOR
    private IEnumerator EnableVR(
        System.Action onStarted,
        System.Action onFailed)
    {
        startingVR = true;

        var settings = XRGeneralSettings.Instance;
        var manager = settings != null
            ? settings.Manager
            : null;

        if (manager == null)
        {
            Debug.LogError("XR Manager not found.");
            startingVR = false;
            onFailed?.Invoke();
            yield break;
        }

        if (!manager.isInitializationComplete)
            yield return manager.InitializeLoader();

        if (manager.activeLoader == null)
        {
            Debug.LogError(
                "Cardboard XR failed to initialize."
            );

            startingVR = false;
            onFailed?.Invoke();
            yield break;
        }

        manager.StartSubsystems();

        if (Api.HasNewDeviceParams())
            Api.ReloadDeviceParams();

        phoneLook.enabled = false;
        cameraController.enabled = false;

        phoneMovement.enabled = false;
        lookToWalk.enabled = !tutorialRailActive;

        phoneControlsCanvas.SetActive(false);
        reticleObject.SetActive(true);
        mainMenuPanel.SetActive(false);

        SetHUDVisibility(false, true);

        vrActive = true;
        startingVR = false;

        Screen.sleepTimeout = SleepTimeout.NeverSleep;

        Debug.Log("Cardboard VR started.");

        onStarted?.Invoke();
    }
#endif

    private void Update()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (!vrActive)
            return;

        Api.UpdateScreenParams();

        if (Api.IsGearButtonPressed)
            Api.ScanDeviceParams();
#endif
    }

    public IEnumerator PrepareForSceneReload()
    {
        if (reticleObject != null)
            reticleObject.SetActive(false);

        SetHUDVisibility(false, false);

        lookToWalk.enabled = false;
        phoneMovement.enabled = false;
        phoneLook.enabled = false;
        cameraController.enabled = false;

        tutorialRailActive = false;

        if (vrActive)
        {
            StopVR();
            yield return null;
        }
    }

    private void StopVR()
    {
        var settings = XRGeneralSettings.Instance;
        var manager = settings != null
            ? settings.Manager
            : null;

        if (manager != null &&
            manager.isInitializationComplete)
        {
            manager.StopSubsystems();
            manager.DeinitializeLoader();
        }

        vrActive = false;

        Screen.sleepTimeout =
            SleepTimeout.SystemSetting;
    }
}
