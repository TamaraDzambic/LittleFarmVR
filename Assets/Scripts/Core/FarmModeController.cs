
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
[SerializeField] private MonoBehaviour reticlePointer;

    [Header("Menu")]
    [SerializeField] private GameObject mainMenuPanel;

    private bool vrActive;
    private bool startingVR;

    private void Start()
    {
        lookToWalk.enabled = false;
        phoneMovement.enabled = false;
        phoneControlsCanvas.SetActive(false);

phoneLook.enabled = false;
cameraController.enabled = false;
reticlePointer.enabled = false;
    }

    public void StartPhoneMode()
    {
        if (vrActive)
            StopVR();

        lookToWalk.enabled = false;
        phoneMovement.enabled = true;
        phoneControlsCanvas.SetActive(true);
        mainMenuPanel.SetActive(false);

phoneLook.enabled = true;
cameraController.enabled = false;
reticlePointer.enabled = false;
    }

    public void StartVRMode()
    {
        if (startingVR)
            return;

#if UNITY_ANDROID && !UNITY_EDITOR
        StartCoroutine(EnableVR());
#else
        // Cardboard XR requires a supported mobile device.
        UnityEngine.Debug.Log(
            "VR selected. XR startup can be tested on Android."
        );

        lookToWalk.enabled = true;
        phoneMovement.enabled = false;
        phoneControlsCanvas.SetActive(false);
        mainMenuPanel.SetActive(false);

phoneLook.enabled = false;
cameraController.enabled = true;
reticlePointer.enabled = true;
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
            UnityEngine.Debug.LogError("XR Manager not found.");
            startingVR = false;
            yield break;
        }

        if (!manager.isInitializationComplete)
            yield return manager.InitializeLoader();

        if (manager.activeLoader == null)
        {
            UnityEngine.Debug.LogError("Cardboard XR failed to initialize.");
            startingVR = false;
            yield break;
        }

        manager.StartSubsystems();

        if (Api.HasNewDeviceParams())
            Api.ReloadDeviceParams();

        vrActive = true;
        startingVR = false;

        lookToWalk.enabled = true;
        phoneMovement.enabled = false;
        phoneControlsCanvas.SetActive(false);
        mainMenuPanel.SetActive(false);
phoneLook.enabled = false;
cameraController.enabled = false;
reticlePointer.enabled = true;
    }
#endif

    private void Update()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (vrActive)
        {
            Api.UpdateScreenParams();

            if (Api.IsGearButtonPressed)
                Api.ScanDeviceParams();
        }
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
    }
}
