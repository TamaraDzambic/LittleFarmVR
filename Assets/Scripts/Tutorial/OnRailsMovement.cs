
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

    [Header("Manual movement")]
    [SerializeField] private LookToWalk lookToWalk;
    [SerializeField] private PhoneMovement phoneMovement;

    private Rigidbody rb;
    private Coroutine movementCoroutine;

    public bool IsMoving { get; private set; }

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

                Vector3 nextPosition = Vector3.MoveTowards(
                    rb.position,
                    target,
                    movementSpeed * Time.fixedDeltaTime
                );

                rb.MovePosition(nextPosition);
            }
        }

        IsMoving = false;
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
    }

    private void DisableManualMovement()
    {
        if (lookToWalk != null)
        {
            lookToWalk.enabled = false;

            // Stop the walking sound when automatic movement begins.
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
