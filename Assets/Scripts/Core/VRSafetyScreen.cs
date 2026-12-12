
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Shown after the player selects VR mode and presses Start,
// before Cardboard XR is started.
// Flow: safety guidelines -> headset preparation countdown -> callback.
public class VRSafetyScreen : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject safetyPanel;
    [SerializeField] private GameObject preparePanel;

    [Header("Safety Panel")]
    [SerializeField] private Button continueButton;
    [SerializeField] private Button backButton;

    [Header("Prepare Panel")]
    [SerializeField] private TMP_Text countdownText;

    [SerializeField, Min(1f)]
    private float countdownSeconds = 10f;

    private Action onConfirmed;
    private Coroutine countdownCoroutine;

    public bool IsOpen { get; private set; }

    private void Awake()
    {
        if (continueButton != null)
            continueButton.onClick.AddListener(OnContinue);

        if (backButton != null)
            backButton.onClick.AddListener(OnBack);

        SetPanels(false, false);
    }

    public void Show(Action confirmed)
    {
        if (IsOpen)
            return;

        IsOpen = true;
        onConfirmed = confirmed;

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);

        SetPanels(true, false);
    }

    private void OnContinue()
    {
        if (!IsOpen || countdownCoroutine != null)
            return;

        SetPanels(false, true);

        countdownCoroutine = StartCoroutine(PrepareCountdown());
    }

    private void OnBack()
    {
        if (!IsOpen || countdownCoroutine != null)
            return;

        Close();

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);
    }

    private IEnumerator PrepareCountdown()
    {
        float remaining = countdownSeconds;

        while (remaining > 0f)
        {
            if (countdownText != null)
            {
                countdownText.text =
                    "Starting in " +
                    Mathf.CeilToInt(remaining) + "...";
            }

            // Real time, independent of Time.timeScale.
            remaining -= Time.unscaledDeltaTime;

            yield return null;
        }

        countdownCoroutine = null;

        Action confirmed = onConfirmed;
        Close();

        confirmed?.Invoke();
    }

    private void Close()
    {
        IsOpen = false;
        onConfirmed = null;

        SetPanels(false, false);
    }

    private void SetPanels(bool safety, bool prepare)
    {
        if (safetyPanel != null)
            safetyPanel.SetActive(safety);

        if (preparePanel != null)
            preparePanel.SetActive(prepare);
    }
}
