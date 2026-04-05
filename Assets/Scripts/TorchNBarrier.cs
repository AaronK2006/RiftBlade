using UnityEngine;
using UnityEngine.Events;

// Torch overlap: tag Torch on self/parent, destroy, count toward GemBarrier clear.
public class TorchNBarrier : MonoBehaviour
{
    public int torchesRequired = 5;
    public UnityEvent onGemBarriersCleared;

    private int _torchCount;
    private bool _gemBarriersCleared;

    public int TorchCount => _torchCount;
    public bool GemBarriersCleared => _gemBarriersCleared;

    private void Awake()
    {
        foreach (Collider2D c in GetComponentsInChildren<Collider2D>(true))
        {
            if (c.gameObject == gameObject)
                continue;
            TorchNBarrierForwarder f = c.GetComponent<TorchNBarrierForwarder>();
            if (f == null)
                f = c.gameObject.AddComponent<TorchNBarrierForwarder>();
            f.Init(this);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        ProcessTorchTrigger(other);
    }

    internal void ProcessTorchTrigger(Collider2D other)
    {
        GameObject torch = FindObjectWithTagUpwards(other.transform, "Torch");
        if (torch == null)
            return;

        Destroy(torch);
        RegisterTorchPicked();
    }

    private static GameObject FindObjectWithTagUpwards(Transform t, string tag)
    {
        for (; t != null; t = t.parent)
        {
            if (t.CompareTag(tag))
                return t.gameObject;
        }

        return null;
    }

    public void RegisterTorchPicked()
    {
        _torchCount++;

        if (_gemBarriersCleared || _torchCount < torchesRequired)
            return;

        _gemBarriersCleared = true;

        try
        {
            foreach (GameObject b in GameObject.FindGameObjectsWithTag("GemBarrier"))
            {
                if (b != null)
                    Destroy(b);
            }
        }
        catch (UnityException)
        {
            Debug.LogWarning("TorchNBarrier: Tag \"GemBarrier\" is not defined in Tag Manager.");
        }

        onGemBarriersCleared?.Invoke();
    }
}

public class TorchNBarrierForwarder : MonoBehaviour
{
    private TorchNBarrier _owner;

    public void Init(TorchNBarrier owner)
    {
        _owner = owner;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        _owner?.ProcessTorchTrigger(other);
    }
}
