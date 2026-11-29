
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
[RequireComponent(typeof(BoxCollider))]
public class VRGazeButton : MonoBehaviour
{
    [SerializeField] private Image progressFill;

    private Button button;
    private BoxCollider boxCollider;
    private RectTransform rectTransform;

    public Button Button => button;

    private void Awake()
    {
        button = GetComponent<Button>();
        boxCollider = GetComponent<BoxCollider>();
        rectTransform = GetComponent<RectTransform>();
    }

    private void LateUpdate()
    {
        if (rectTransform == null || boxCollider == null)
            return;

        Rect rect = rectTransform.rect;

        boxCollider.center = new Vector3(
            rect.center.x,
            rect.center.y,
            0f
        );

        boxCollider.size = new Vector3(
            rect.width,
            rect.height,
            2f
        );
    }

    public void SetProgress(float progress)
    {
        if (progressFill != null)
        {
            progressFill.fillAmount =
                Mathf.Clamp01(progress);
        }
    }

    public void ResetProgress()
    {
        SetProgress(0f);
    }

    private void OnDisable()
    {
        ResetProgress();
    }
}
