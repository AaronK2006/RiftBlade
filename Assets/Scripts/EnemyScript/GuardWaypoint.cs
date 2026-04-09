using UnityEngine;

// Place on empty GameObjects in the scene to define guard patrol stops.
public class GuardWaypoint : MonoBehaviour
{
    [Tooltip("Seconds the guard idles at this stop before moving on")]
    public float waitTime = 1.5f;

    [Tooltip("World-space angles to look at while waiting. 0=right, 90=up, 180=left, -90=down")]
    public float[] lookAngles = { 0f, 90f };

    [Tooltip("Seconds spent rotating to and holding each look angle")]
    public float lookDuration = 0.8f;

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 0.18f);

        Gizmos.color = Color.cyan;
        foreach (float angle in lookAngles)
        {
            Vector2 dir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
            Gizmos.DrawRay(transform.position, (Vector3)dir * 0.5f);
        }
    }
}
