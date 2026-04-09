using System;
using UnityEngine;

// Place one instance in each scene that uses guards.
public class SwarmManager : MonoBehaviour
{
    public static SwarmManager Instance { get; private set; }

    public static event Action<Transform> OnSwarmTriggered;
    public static event Action            OnSwarmEnded;

    [Tooltip("Seconds before guards automatically return to patrol. 0 = never auto-end.")]
    [SerializeField] private float swarmDuration = 45f;

    private bool  _swarming   = false;
    private float _swarmTimer = 0f;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Update()
    {
        if (!_swarming || swarmDuration <= 0f) return;
        _swarmTimer -= Time.deltaTime;
        if (_swarmTimer <= 0f) EndSwarm();
    }

    public void TriggerSwarm(Transform player)
    {
        if (_swarming) return;
        _swarming   = true;
        _swarmTimer = swarmDuration;
        OnSwarmTriggered?.Invoke(player);
        Debug.Log("[SwarmManager] Swarm triggered.");
    }

    public void EndSwarm()
    {
        _swarming = false;
        OnSwarmEnded?.Invoke();
    }
}
