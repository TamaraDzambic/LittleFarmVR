
using UnityEngine;

public class RailRoute : MonoBehaviour
{
    [SerializeField] private Transform[] waypoints;

    public Transform[] GetWaypoints()
    {
        return waypoints;
    }

    private void OnDrawGizmosSelected()
    {
        if (waypoints == null)
            return;

        Gizmos.color = Color.green;

        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] == null)
                continue;

            Gizmos.DrawSphere(
                waypoints[i].position,
                0.12f
            );

            if (i > 0 && waypoints[i - 1] != null)
            {
                Gizmos.DrawLine(
                    waypoints[i - 1].position,
                    waypoints[i].position
                );
            }
        }
    }
}
