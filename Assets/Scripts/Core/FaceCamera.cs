
using UnityEngine;

public class FaceCamera : MonoBehaviour
{
    private Transform targetCamera;

    private void LateUpdate()
    {
        if (targetCamera == null)
        {
            if (Camera.main == null)
                return;

            targetCamera = Camera.main.transform;
        }

        // Keep the canvas upright and rotate only around the Y axis.
        Vector3 direction = targetCamera.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        transform.rotation = Quaternion.LookRotation(-direction, Vector3.up);
    }
}
