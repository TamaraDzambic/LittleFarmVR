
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

    // Manual movement can be disabled during tutorial routes.
    // Camera rotation must remain available.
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

    public void StartVRMode()
    {
        if (startingVR || vrActive)
            return;

        isVRMode = true;
        tutorialRailActive = false;

#if UNITY_ANDROID && !UNITY_EDITOR
        StartCoroutine(EnableVR());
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
#endif
    }

    // Used by Pause and planting menus.
    public void SetMovementPaused(bool paused)
    {
        if (paused)
        {
            lookToWalk.enabled = false;
            phoneMovement.enabled = false;
            phoneLook.enabled = false;

            // Keep camera tracking active in VR.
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

    // Used only by TutorialManager.
    public void SetTutorialRailMovement(bool onRails)
    {
        tutorialRailActive = onRails;

        if (onRails)
        {
            ApplyTutorialRailControls();
        }
        else
        {
            RestoreManualControls();
        }
    }

    private void ApplyTutorialRailControls()
    {
        // Automatic movement is controlled by OnRailsMovement.
        lookToWalk.enabled = false;
        phoneMovement.enabled = false;

        // Phone users can still look around.
        phoneLook.enabled = !isVRMode;

        // Hide joystick during automatic movement.
        phoneControlsCanvas.SetActive(false);

        // VR camera tracking remains unchanged.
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

#if UNITY_ANDROID && !UNITY_EDITOR
    private IEnumerator EnableVR()
    {
        startingVR = true;

        var settings = XRGeneralSettings.Instance;
        var manager = settings != null ? settings.Manager : null;

        if (manager == null)
        {
            Debug.LogError("XR Manager not found.");
            startingVR = false;
            yield break;
        }

        if (!manager.isInitializationComplete)
            yield return manager.InitializeLoader();

        if (manager.activeLoader == null)
        {
            Debug.LogError("Cardboard XR failed to initialize.");
            startingVR = false;
            yield break;
        }

        manager.StartSubsystems();

        if (Api.HasNewDeviceParams())
            Api.ReloadDeviceParams();

        phoneLook.enabled = false;
        cameraController.enabled = false;
        phoneMovement.enabled = false;

        // Do not reactivate LookToWalk if tutorial rails
        // have already started during XR initialization.
        lookToWalk.enabled = !tutorialRailActive;

        phoneControlsCanvas.SetActive(false);
        reticleObject.SetActive(true);
        mainMenuPanel.SetActive(false);

        SetHUDVisibility(false, true);

        vrActive = true;
        startingVR = false;

        Screen.sleepTimeout = SleepTimeout.NeverSleep;

        Debug.Log("Cardboard VR started.");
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

            // Allow one frame for XR shutdown.
            yield return null;
        }
    }

    private void StopVR()
    {
        var settings = XRGeneralSettings.Instance;
        var manager = settings != null ? settings.Manager : null;

        if (manager != null &&
            manager.isInitializationComplete)
        {
            manager.StopSubsystems();
            manager.DeinitializeLoader();
        }

        vrActive = false;
        Screen.sleepTimeout = SleepTimeout.SystemSetting;
    }
}
