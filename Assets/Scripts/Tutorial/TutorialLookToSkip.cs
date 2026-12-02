
using UnityEngine;
using UnityEngine.UI;

public class TutorialLookToSkip : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform vrCamera;
    [SerializeField] private TutorialManager tutorialManager;
    [SerializeField] private Image progressFill;

    [Header("Gaze Settings")]
    [SerializeField, Range(10f, 85f)]
    private float activationAngle = 50f;

    [SerializeField, Min(0.1f)]
    private float dwellTime = 1.5f;

    private float lookTimer;
    private bool isLookingUp;

    private void OnEnable()
    {
        ResetProgress();
    }

    private void OnDisable()
    {
        ResetProgress();
    }

    private void Update()
    {
        if (vrCamera == null ||
            tutorialManager == null ||
            !tutorialManager.IsActive ||
            Time.timeScale == 0f)
        {
            ResetProgress();
            return;
        }

        float lookAngle = Mathf.Asin(
            Mathf.Clamp(vrCamera.forward.y, -1f, 1f)
        ) * Mathf.Rad2Deg;

        if (lookAngle < activationAngle)
        {
            ResetProgress();
            return;
        }

        // Play selection sound once when looking up.
        if (!isLookingUp)
        {
            isLookingUp = true;

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayButtonSelect();
        }

        lookTimer += Time.unscaledDeltaTime;

        float progress = Mathf.Clamp01(
            lookTimer / dwellTime
        );

        if (progressFill != null)
            progressFill.fillAmount = progress;

        if (progress < 1f)
            return;

        // Play click sound when the gaze activation completes.
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClick();

        ResetProgress();

        tutorialManager.SkipTutorial();
    }

    private void ResetProgress()
    {
        lookTimer = 0f;
        isLookingUp = false;

        if (progressFill != null)
            progressFill.fillAmount = 0f;
    }
}
