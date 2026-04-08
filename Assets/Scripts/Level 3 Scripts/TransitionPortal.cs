using UnityEngine;

public class TransitionPortal : MonoBehaviour
{
    [SerializeField] private GameObject boss;
    
    private SpriteRenderer _spriteRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        gameObject.SetActive(false);
        
    }
}
