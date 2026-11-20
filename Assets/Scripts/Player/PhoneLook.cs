
using UnityEngine;
using UnityEngine.EventSystems;

public class PhoneLook : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Transform playerCamera;
    [SerializeField] private RectTransform joystickArea;

    [Header("Sensitivity")]
    [SerializeField] private float sensitivity = 0.15f;
    [SerializeField] private float minPitch = -75f;
    [SerializeField] private float maxPitch = 75f;

    private float pitch;
    private int lookFingerId = -1;

#if UNITY_EDITOR
private bool mouseDragging;
private Vector2 lastMousePosition;
#endif

    private void OnEnable()
    {
        lookFingerId = -1;

        if (playerCamera != null)
        {
            pitch = Mathf.DeltaAngle(
                0f, playerCamera.localEulerAngles.x
            );
        }
    }

    private bool IsOverJoystick(Vector2 position)
    {
        return joystickArea != null &&
            RectTransformUtility.RectangleContainsScreenPoint(
                joystickArea, position, null
            );
    }

private void RotateCamera(Vector2 delta)
{
    float yaw = -delta.x * sensitivity;

    pitch = Mathf.Clamp(
        pitch + delta.y * sensitivity,
        minPitch,
        maxPitch
    );

    player.Rotate(Vector3.up, yaw);

    playerCamera.localRotation =
        Quaternion.Euler(pitch, 0f, 0f);
}

private void Update()
{
#if UNITY_EDITOR
    if (Input.GetMouseButtonDown(0))
    {
        mouseDragging = !IsOverJoystick(Input.mousePosition);
        lastMousePosition = Input.mousePosition;
    }

    if (Input.GetMouseButton(0) && mouseDragging)
    {
        Vector2 currentPosition = Input.mousePosition;
        Vector2 delta = currentPosition - lastMousePosition;

        RotateCamera(delta);
        lastMousePosition = currentPosition;
    }

    if (Input.GetMouseButtonUp(0))
    {
        mouseDragging = false;
    }
#else
    foreach (Touch touch in Input.touches)
    {
        if (touch.phase == TouchPhase.Began &&
            lookFingerId == -1 &&
            !IsOverJoystick(touch.position) &&
            (EventSystem.current == null ||
             !EventSystem.current.IsPointerOverGameObject(touch.fingerId)))
        {
            lookFingerId = touch.fingerId;
        }

        if (touch.fingerId != lookFingerId)
            continue;

        if (touch.phase == TouchPhase.Moved)
        {
            RotateCamera(touch.deltaPosition);
        }

        if (touch.phase == TouchPhase.Ended ||
            touch.phase == TouchPhase.Canceled)
        {
            lookFingerId = -1;
        }
    }
#endif
}
}
