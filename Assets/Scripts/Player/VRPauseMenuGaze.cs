
using UnityEngine;

public class VRPauseMenuGaze : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera vrCamera;

    [Header("Gaze settings")]
    [SerializeField, Min(0.1f)]
    private float dwellTime = 1.5f;

    [SerializeField, Min(0.5f)]
    private float maxDistance = 5f;

    [SerializeField] private LayerMask interactiveLayers;

    private VRGazeButton currentButton;
    private float gazeTimer;
    private bool activated;

    private void Update()
    {
        if (vrCamera == null)
        {
            ClearSelection();
            return;
        }

        VRGazeButton hoveredButton = FindGazedButton();

        if (hoveredButton != currentButton)
        {
            ClearSelection();
            currentButton = hoveredButton;

            if (currentButton != null &&
                AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayButtonSelect();
            }
        }

        if (currentButton == null || activated)
            return;

        gazeTimer += Time.unscaledDeltaTime;

        float progress = Mathf.Clamp01(gazeTimer / dwellTime);

        currentButton.SetProgress(progress);

        if (progress < 1f)
            return;

        activated = true;

        VRGazeButton selectedButton = currentButton;

        Debug.Log(
            $"VR gaze selected: {selectedButton.name}"
        );

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClick();

        selectedButton.Button.onClick.Invoke();
    }

    private VRGazeButton FindGazedButton()
    {
        Ray ray = new Ray(
            vrCamera.transform.position,
            vrCamera.transform.forward
        );

        RaycastHit[] hits = Physics.RaycastAll(
            ray,
            maxDistance,
            interactiveLayers,
            QueryTriggerInteraction.Collide
        );

        VRGazeButton closestButton = null;
        float closestDistance = float.MaxValue;

        foreach (RaycastHit hit in hits)
        {
            VRGazeButton gazeButton =
                hit.collider.GetComponentInParent<VRGazeButton>();

            if (gazeButton == null ||
                !gazeButton.isActiveAndEnabled ||
                !gazeButton.gameObject.activeInHierarchy ||
                !gazeButton.Button.IsInteractable())
            {
                continue;
            }

            if (hit.distance < closestDistance)
            {
                closestDistance = hit.distance;
                closestButton = gazeButton;
            }
        }

        return closestButton;
    }

    private void ClearSelection()
    {
        if (currentButton != null)
            currentButton.ResetProgress();

        currentButton = null;
        gazeTimer = 0f;
        activated = false;
    }

    private void OnDisable()
    {
        ClearSelection();
    }
}
