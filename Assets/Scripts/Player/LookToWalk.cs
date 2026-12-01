
/*
 * Copyright (c) 2026 Vasilije Bursać. All rights reserved.
 *
 * Project: Mobile VR demo with Google Cardboard SDK
 * Course:  Virtual Reality Systems
 *          Faculty of Technical Sciences, University of Novi Sad
 *
 * This file is original code written by the author as teaching
 * material for the course above.
 *
 * Students enrolled in the course may use, modify and extend this
 * code for learning purposes and for completing their academic
 * assignments and projects. This notice must be retained in all
 * copies and modified versions.
 *
 * Republishing or redistributing this code, in original or modified
 * form, as standalone educational material, tutorials or teaching
 * resources is not permitted without prior explicit written
 * permission from the author. Presenting the original implementation
 * as one's own work is not permitted.
 *
 * Third-party components (e.g. the Google Cardboard SDK) are not
 * covered by this notice and remain subject to their respective
 * authorship, copyright and licensing terms.
 *
 * For permission requests or to report misuse, contact:
 * vasilijebursac@uns.ac.rs
 */

using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(AudioSource))]
public class LookToWalk : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkingSpeed = 3.0f;

    [SerializeField, Min(0.1f)]
    private float acceleration = 3.0f;

    [SerializeField, Min(0.1f)]
    private float deceleration = 5.0f;

    [Header("Walking Audio")]
    [SerializeField] private AudioClip walkingAudioEffect;

    [Tooltip("How far down the user must look to start walking.")]
    [SerializeField] private float minLookDownAngle = 15f;

    [Tooltip("Looking further down than this stops walking.")]
    [SerializeField] private float maxLookDownAngle = 75f;

    private Camera mainCamera;
    private Rigidbody rb;
    private AudioSource audioSource;
    private bool isWalking;

    public float CurrentSpeed { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = walkingAudioEffect;
        audioSource.loop = true;
    }

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (mainCamera == null)
            return;

        float pitch = GetHeadPitch();

        isWalking =
            pitch >= minLookDownAngle &&
            pitch <= maxLookDownAngle;

        UpdateWalkingAudio();
    }

    private void FixedUpdate()
    {
        float targetSpeed = isWalking ? walkingSpeed : 0f;

        float speedChange = isWalking
            ? acceleration
            : deceleration;

        CurrentSpeed = Mathf.MoveTowards(
            CurrentSpeed,
            targetSpeed,
            speedChange * Time.fixedDeltaTime
        );

        if (CurrentSpeed <= 0.001f || mainCamera == null)
            return;

        MovePlayer();
    }

    private float GetHeadPitch()
    {
        return Mathf.DeltaAngle(
            0f,
            mainCamera.transform.localEulerAngles.x
        );
    }

    private void UpdateWalkingAudio()
    {
        if (walkingAudioEffect == null)
            return;

        bool shouldPlay = CurrentSpeed > 0.1f;

        if (shouldPlay && !audioSource.isPlaying)
            audioSource.Play();
        else if (!shouldPlay && audioSource.isPlaying)
            audioSource.Stop();
    }

    private void MovePlayer()
    {
        Vector3 newPosition =
            rb.position +
            Time.fixedDeltaTime *
            CurrentSpeed *
            GetWalkDirection();

        rb.MovePosition(newPosition);
    }

    private Vector3 GetWalkDirection()
    {
        Vector3 direction = mainCamera.transform.forward;
        direction.y = 0f;

        return direction.normalized;
    }

    private void OnDisable()
    {
        isWalking = false;
        CurrentSpeed = 0f;

        if (audioSource != null)
            audioSource.Stop();
    }
}
