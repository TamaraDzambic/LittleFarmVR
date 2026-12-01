
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;

public class VRComfortVignette : MonoBehaviour
{
    [Header("Movement Sources")]
    [SerializeField] private LookToWalk lookToWalk;
    [SerializeField] private OnRailsMovement onRailsMovement;

    [Header("Vignette")]
    [SerializeField] private RawImage vignetteImage;

    [SerializeField, Range(0f, 1f)]
    private float maxIntensity = 0.8f;

    [SerializeField, Range(0f, 1f)]
    private float innerRadius = 0.3f;

    [SerializeField, Range(0f, 1f)]
    private float outerRadius = 0.65f;

    [SerializeField, Min(0.1f)]
    private float transitionSpeed = 3f;

    [Header("Testing")]
    [SerializeField]
    private bool previewInEditor = false;

    private Texture2D vignetteTexture;
    private float currentIntensity;

    private const int TextureSize = 256;

    private void Awake()
    {
        if (vignetteImage == null)
        {
            Debug.LogError(
                "VRComfortVignette: VignetteImage is missing."
            );
            enabled = false;
            return;
        }

        vignetteImage.raycastTarget = false;

        vignetteTexture = CreateVignetteTexture();
        vignetteImage.texture = vignetteTexture;

        SetIntensity(0f);
    }

    private void Update()
    {
        bool vrActive = XRSettings.isDeviceActive;

#if UNITY_EDITOR
        vrActive = previewInEditor;
#endif

        float targetIntensity = 0f;

        if (vrActive)
        {
            float currentSpeed = GetCurrentMovementSpeed();

            // The maximum movement speed is approximately 5.
            float speedFactor = Mathf.Clamp01(
                currentSpeed / 5f
            );

            targetIntensity = maxIntensity * speedFactor;
        }

        currentIntensity = Mathf.MoveTowards(
            currentIntensity,
            targetIntensity,
            transitionSpeed * Time.deltaTime
        );

        SetIntensity(currentIntensity);
    }

    private float GetCurrentMovementSpeed()
    {
        float speed = 0f;

        if (lookToWalk != null &&
            lookToWalk.isActiveAndEnabled)
        {
            speed = lookToWalk.CurrentSpeed;
        }

        if (onRailsMovement != null &&
            onRailsMovement.isActiveAndEnabled &&
            onRailsMovement.IsMoving)
        {
            speed = Mathf.Max(
                speed,
                onRailsMovement.CurrentSpeed
            );
        }

        return speed;
    }

    private void SetIntensity(float intensity)
    {
        if (vignetteImage == null)
            return;

        vignetteImage.color = new Color(
            1f, 1f, 1f, intensity
        );
    }

    private Texture2D CreateVignetteTexture()
    {
        Texture2D texture = new Texture2D(
            TextureSize,
            TextureSize,
            TextureFormat.RGBA32,
            false
        );

        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;

        Color[] pixels = new Color[
            TextureSize * TextureSize
        ];

        float safeOuterRadius = Mathf.Max(
            outerRadius,
            innerRadius + 0.001f
        );

        for (int y = 0; y < TextureSize; y++)
        {
            for (int x = 0; x < TextureSize; x++)
            {
                float u = (x + 0.5f) / TextureSize;
                float v = (y + 0.5f) / TextureSize;

                float distance = Vector2.Distance(
                    new Vector2(u, v),
                    new Vector2(0.5f, 0.5f)
                ) * 2f;

                float fade = Mathf.InverseLerp(
                    innerRadius,
                    safeOuterRadius,
                    distance
                );

                fade = fade * fade * (3f - 2f * fade);

                pixels[y * TextureSize + x] =
                    new Color(0f, 0f, 0f, fade);
            }
        }

        texture.SetPixels(pixels);
        texture.Apply(false, true);

        return texture;
    }

    private void OnDisable()
    {
        currentIntensity = 0f;
        SetIntensity(0f);
    }

    private void OnDestroy()
    {
        if (vignetteTexture != null)
            Destroy(vignetteTexture);
    }
}

