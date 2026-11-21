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

using System;
using UnityEngine;

// Moves the player in the direction they are facing while they look down past a set angle,
// and plays a looping walking sound while moving.
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(AudioSource))]
public class LookToWalk : MonoBehaviour
{
    [SerializeField] private float walkingSpeed = 3.0f;
    [SerializeField] private AudioClip walkingAudioEffect;

    [Tooltip("How far down (in degrees) the user must look to start walking.")]
    [SerializeField] private float minLookDownAngle = 15f;

    [Tooltip("Looking further down than this (in degrees) stops walking. 90 means no upper limit.")]
    [SerializeField] private float maxLookDownAngle = 75f;

    private Camera mainCamera;
    private Rigidbody rb;
    private AudioSource audioSource;
    private bool isWalking = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        audioSource = GetComponent<AudioSource>();
        audioSource.clip = walkingAudioEffect;
    }

    // Start is called before the first frame update
    void Start()
    {
        mainCamera = Camera.main;
    }

    // Update is called once per frame
    private void Update()
    {
        float pitch = GetHeadPitch();
        isWalking = pitch >= minLookDownAngle && pitch <= maxLookDownAngle;

        UpdateWalkingAudio();
    }

    private void FixedUpdate()
    {
        if (isWalking)
        {
            MovePlayer();
        }
    }

    // Returns the head's tilt relative to the player's body:
    // positive when looking down, negative when looking up.
    private float GetHeadPitch()
    {
        // Local Euler angles = “head tilt relative to the body” - Using eulerAngles in world space could break the angle detection if the parent rotates
        // Local angles stay correct even if the player body itself rotates.
        // localEulerAngles returns 0–360; DeltaAngle converts it to -180–180.
        return Mathf.DeltaAngle(0f, mainCamera.transform.localEulerAngles.x);
    }

    private void UpdateWalkingAudio()
    {
        if (isWalking && !audioSource.isPlaying)
        {
            audioSource.Play();
        }
        else if (!isWalking && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }

    private void MovePlayer()
    {
        Vector3 newPosition = rb.position + Time.fixedDeltaTime * walkingSpeed * GetWalkDirection();
        rb.MovePosition(newPosition);
    }

    // Returns the direction the user is facing, flattened onto the ground plane,
    // so looking up or down doesn't make the player rise or sink.
    private Vector3 GetWalkDirection()
    {
        // Walk along the ground in the direction the user is facing, ignoring head tilt.
        Vector3 direction = mainCamera.transform.forward;
        // Keep player (and its head) at the same height.
        direction.y = 0f;
        // Normalization ensures predictable consistent speed independent of direction (avoids length's dependency on rotation and floating-point error).
        return direction.normalized;
    }
}
