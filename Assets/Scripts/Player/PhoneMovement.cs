
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PhoneMovement : MonoBehaviour
{
    [SerializeField] private VirtualJoystick joystick;
    [SerializeField] private Transform playerCamera;
    [SerializeField] private float moveSpeed = 3f;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (joystick == null || playerCamera == null)
            return;

        Vector2 input = joystick.Direction;

        Vector3 forward = playerCamera.forward;
        Vector3 right = playerCamera.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 movement =
            forward * input.y + right * input.x;

        movement = Vector3.ClampMagnitude(movement, 1f);

        rb.MovePosition(
            rb.position + movement * moveSpeed * Time.fixedDeltaTime
        );
    }
}
