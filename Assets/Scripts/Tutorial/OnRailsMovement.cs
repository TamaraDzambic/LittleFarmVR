
using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class OnRailsMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField, Min(0.1f)]
    private float movementSpeed = 1.5f;

    [SerializeField, Min(0.01f)]
    private float stoppingDistance = 0.05f;

    [Header("Comfort")]
    [SerializeField, Min(0.1f)]
    private float acceleration = 2.0f;

    [SerializeField, Min(0.1f)]
    private float deceleration = 3.0f;

    [Header("Manual Movement")]
    [SerializeField] private LookToWalk lookToWalk;
    [SerializeField] private PhoneMovement phoneMovement;

    private Rigidbody rb;
    private Coroutine movementCoroutine;

    public bool IsMoving { get; private set; }
    public float CurrentSpeed { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void MoveAlongPath(
        Transform[] waypoints,
        Action onComplete = null)
    {
        if (waypoints == null || waypoints.Length == 0)
        {
            Debug.LogWarning(
                "OnRailsMovement: No waypoints provided."
            );
            return;
        }

        StopMovement();
        DisableManualMovement();

        IsMoving = true;
        CurrentSpeed = 0f;

        movementCoroutine = StartCoroutine(
            FollowPath(waypoints, onComplete)
        );
    }

    private IEnumerator FollowPath(
        Transform[] waypoints,
        Action onComplete)
    {
        foreach (Transform waypoint in waypoints)
        {
            if (waypoint == null)
                continue;

            while (true)
            {
                yield return new WaitForFixedUpdate();

                if (waypoint == null)
                    break;

                Vector3 target = waypoint.position;
                target.y = rb.position.y;

                float distance = Vector3.Distance(
                    rb.position,
                    target
                );

                if (distance <= stoppingDistance)
                    break;

                // Slow down as the player approaches a waypoint.
                float brakingSpeed = Mathf.Sqrt(
                    2f * deceleration * distance
                );

                float targetSpeed = Mathf.Min(
                    movementSpeed,
                    brakingSpeed
                );

                float speedChange =
                    targetSpeed < CurrentSpeed
                        ? deceleration
                        : acceleration;

                CurrentSpeed = Mathf.MoveTowards(
                    CurrentSpeed,
                    targetSpeed,
                    speedChange * Time.fixedDeltaTime
                );

                Vector3 nextPosition = Vector3.MoveTowards(
                    rb.position,
                    target,
                    CurrentSpeed * Time.fixedDeltaTime
                );

                rb.MovePosition(nextPosition);
            }

            // The player has reached this waypoint.
            CurrentSpeed = 0f;
        }

        IsMoving = false;
        CurrentSpeed = 0f;
        movementCoroutine = null;

        Debug.Log("OnRailsMovement: Route completed.");

        onComplete?.Invoke();
    }

    public void StopMovement()
    {
        if (movementCoroutine != null)
        {
            StopCoroutine(movementCoroutine);
            movementCoroutine = null;
        }

        IsMoving = false;
        CurrentSpeed = 0f;
    }

    private void DisableManualMovement()
    {
        if (lookToWalk != null)
        {
            lookToWalk.enabled = false;

            AudioSource walkingAudio =
                lookToWalk.GetComponent<AudioSource>();

            if (walkingAudio != null)
                walkingAudio.Stop();
        }

        if (phoneMovement != null)
            phoneMovement.enabled = false;
    }

    private void OnDisable()
    {
        StopMovement();
    }
}
