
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

    private bool vrActive;
    private bool startingVR;

    private void Start()
    {
        lookToWalk.enabled = false;
        phoneMovement.enabled = false;

        phoneLook.enabled = false;
        cameraController.enabled = false;

        phoneControlsCanvas.SetActive(false);
        reticleObject.SetActive(false);
    }

    public void StartPhoneMode()
    {
        if (startingVR)
            return;

        if (vrActive)
            StopVR();

        // Phone movement and camera controls
        lookToWalk.enabled = false;
        phoneMovement.enabled = true;

        phoneLook.enabled = true;
        cameraController.enabled = false;

        // Phone UI
        phoneControlsCanvas.SetActive(true);
        reticleObject.SetActive(false);
        mainMenuPanel.SetActive(false);

        Debug.Log("Phone mode started.");
    }

    public void StartVRMode()
    {
        if (startingVR || vrActive)
            return;

#if UNITY_ANDROID && !UNITY_EDITOR
        StartCoroutine(EnableVR());
#else
        // Simulate VR head movement with the mouse in Unity Editor.
        lookToWalk.enabled = true;
        phoneMovement.enabled = false;

        phoneLook.enabled = false;
        cameraController.enabled = true;

        phoneControlsCanvas.SetActive(false);
        reticleObject.SetActive(true);
        mainMenuPanel.SetActive(false);

        Debug.Log("VR simulation started in Unity Editor.");
#endif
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

        // Cardboard controls the camera on Android.
        phoneLook.enabled = false;
        cameraController.enabled = false;

        phoneMovement.enabled = false;
        lookToWalk.enabled = true;

        phoneControlsCanvas.SetActive(false);
        reticleObject.SetActive(true);
        mainMenuPanel.SetActive(false);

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

    private void StopVR()
    {
        var settings = XRGeneralSettings.Instance;
        var manager = settings != null ? settings.Manager : null;

        if (manager != null && manager.isInitializationComplete)
        {
            manager.StopSubsystems();
            manager.DeinitializeLoader();
        }

        vrActive = false;
        Screen.sleepTimeout = SleepTimeout.SystemSetting;
    }
}
