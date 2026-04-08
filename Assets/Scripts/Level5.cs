using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using TMPro;



// Time rift + gem pickup (TorchNBarrier-style triggers + forwarders). p3 is final destination only (no zone, no gem).
[RequireComponent(typeof(Rigidbody2D))]
public class Level5 : MonoBehaviour
{
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private string level5SceneName = "Level-5";
    public float subLevelTimeLimitSeconds = 300f;
    public Vector2 p0 = new Vector2(19f, 45f);
    public Vector2 p1 = new Vector2(40f, 40f);
    public Vector2 p2 = new Vector2(0f, 0f);
    public Vector2 p3 = new Vector2(3f, 3f);

    [SerializeField] private string[] level5GemTags;
    [SerializeField] private UnityEvent[] level5OnTimeoutResetByZone;
    [SerializeField] private UnityEvent onAllGemsCollected;

    private Rigidbody2D _rb;
    private List<SubZone> _activeZones;
    private int _currentIndex;
    private float _timerRemaining;
    private bool _teleportActive;

    public bool AppliesToCurrentScene()
    {
        return SceneManager.GetActiveScene().name == level5SceneName;
    }

    public Vector3 GetRiftStartPosition(float z)
    {
        return new Vector3(p0.x, p0.y, z);
    }

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();

        if (AppliesToCurrentScene())
        {
            SubZone[] built = BuildZonesFromPositions();
            _activeZones = new List<SubZone>(built);
            _currentIndex = 0;
            _timerRemaining = subLevelTimeLimitSeconds;
            _teleportActive = true;
        }

        if (!AppliesToCurrentScene())
            return;

        foreach (Collider2D c in GetComponentsInChildren<Collider2D>(true))
        {
            if (c.gameObject == gameObject)
                continue;
            Level5TriggerRelay r = c.GetComponent<Level5TriggerRelay>();
            if (r == null)
                r = c.gameObject.AddComponent<Level5TriggerRelay>();
            r.Init(this);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        ProcessGemTrigger(other);
    }

    internal void ProcessGemTrigger(Collider2D other)
    {
        if (!_teleportActive || _activeZones == null || _activeZones.Count == 0)
            return;

        for (int i = 0; i < _activeZones.Count; i++)
        {
            string tag = _activeZones[i].gemTag;
            if (string.IsNullOrEmpty(tag))
                continue;

            GameObject gemRoot = FindObjectWithTagUpwards(other.transform, tag);
            if (gemRoot == null)
                continue;

            RemoveZoneAtIndex(i);
            Destroy(gemRoot);
            return;
        }
    }

    private static GameObject FindObjectWithTagUpwards(Transform t, string expectedTag)
    {
        for (; t != null; t = t.parent)
        {
            if (string.Equals(t.tag, expectedTag, StringComparison.OrdinalIgnoreCase))
                return t.gameObject;
        }

        return null;
    }

    private void Update()
    {
        if (!_teleportActive || _activeZones == null || _activeZones.Count == 0)
            return;

        _timerRemaining -= Time.deltaTime;
        if (_timerRemaining <= 0f)
            OnTimeExpired();
        
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(_timerRemaining / 60f);
            int seconds = Mathf.CeilToInt(_timerRemaining % 60f);
            if (seconds == 60) { seconds = 0; minutes++; }
            timerText.text = string.Format("{0}:{1:00}", minutes, seconds);
        }
    }

    private SubZone[] BuildZonesFromPositions()
    {
        Vector2[] positions = { p0, p1, p2 };
        var zones = new SubZone[3];
        for (int i = 0; i < 3; i++)
        {
            string tag = "gem" + (i + 1);
            if (level5GemTags != null && level5GemTags.Length > i && !string.IsNullOrEmpty(level5GemTags[i]))
                tag = level5GemTags[i];

            zones[i] = new SubZone
            {
                teleportPosition = positions[i],
                gemTag = tag
            };

            if (level5OnTimeoutResetByZone != null && i < level5OnTimeoutResetByZone.Length && level5OnTimeoutResetByZone[i] != null)
                zones[i].onForcedToNextSubLevelResetThisZone = level5OnTimeoutResetByZone[i];
        }

        return zones;
    }

    private void RemoveZoneAtIndex(int indexInActiveList)
    {
        _activeZones.RemoveAt(indexInActiveList);

        if (_activeZones.Count == 0)
        {
            _teleportActive = false;

            PlayerMovement pm = GetComponent<PlayerMovement>() ?? GetComponentInParent<PlayerMovement>();
            Transform moveTarget = pm != null ? pm.transform : transform;
            float z = pm != null ? pm.SpawnZ : moveTarget.position.z;
            Vector2 p = p3;
            Rigidbody2D body = pm != null ? pm.GetComponent<Rigidbody2D>() : _rb;

            if (body != null)
            {
                body.position = p;
                body.linearVelocity = Vector2.zero;
                body.angularVelocity = 0f;
            }

            moveTarget.position = new Vector3(p.x, p.y, z);
            Physics2D.SyncTransforms();

            if (timerText != null)
                timerText.gameObject.SetActive(false);
                
            onAllGemsCollected?.Invoke();
            return;
        }

        _currentIndex = 0;
        MovePlayerToCurrentZone(true);
        _timerRemaining = subLevelTimeLimitSeconds;
    }

    private void OnTimeExpired()
    {
        if (_activeZones == null || _activeZones.Count == 0)
            return;

        SubZone leftZone = _activeZones[_currentIndex];
        leftZone.onForcedToNextSubLevelResetThisZone?.Invoke();

        _currentIndex = (_currentIndex + 1) % _activeZones.Count;
        MovePlayerToCurrentZone(true);
        _timerRemaining = subLevelTimeLimitSeconds;
    }

    private void MovePlayerToCurrentZone(bool clearVelocity)
    {
        PlayerMovement pm = GetComponent<PlayerMovement>() ?? GetComponentInParent<PlayerMovement>();
        Transform moveTarget = pm != null ? pm.transform : transform;
        float z = pm != null ? pm.SpawnZ : moveTarget.position.z;

        Vector2 p = _activeZones[_currentIndex].teleportPosition;
        Rigidbody2D body = pm != null ? pm.GetComponent<Rigidbody2D>() : _rb;

        // Teleport must update the Rigidbody2D, not only the transform, or physics/gravity/collisions pull the body (e.g. down to ground tiles).
        if (body != null)
        {
            body.position = p;
            if (clearVelocity)
            {
                body.linearVelocity = Vector2.zero;
                body.angularVelocity = 0f;
            }
        }

        moveTarget.position = new Vector3(p.x, p.y, z);
        Physics2D.SyncTransforms();
    }

    [System.Serializable]
    private class SubZone
    {
        public Vector2 teleportPosition;
        public string gemTag = "gem1";
        public UnityEvent onForcedToNextSubLevelResetThisZone;
    }
}

public class Level5TriggerRelay : MonoBehaviour
{
    private Level5 _owner;

    public void Init(Level5 owner)
    {
        _owner = owner;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        _owner?.ProcessGemTrigger(other);
    }
}
