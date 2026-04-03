using System.Collections;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement and Initial Position")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private GameObject changeMenu;
    [SerializeField] private float startX, startY, startZ;
    
    [Header("Reference")]
    [SerializeField] private PlayerXP playerXp;
    
    private static readonly int IsMoving = Animator.StringToHash("isMoving");
    private static readonly int Dead = Animator.StringToHash("Death");
    private static readonly int Attacking = Animator.StringToHash("Attack");
    private static readonly int Hit = Animator.StringToHash("Hit");
    

    private Rigidbody2D _rb;
    private Animator _animator;
    public SpriteRenderer spriteRenderer;
    private Vector2 _movement;
    private Vector3 _startPosition;
    
    private int _xp;
    private bool _isAttacking;
    private Camera _cam;

    private bool _isRedKnight;
    private bool _isMetalKnight;

    private Color _initialColor;
    

    private void Awake()
    {
        changeMenu.SetActive(false);
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        _startPosition = new Vector3(startX, startY, startZ);
        transform.position = _startPosition;
        _cam = Camera.main;
        _initialColor = spriteRenderer.color;
    }


    private void Update()
    {
        _movement.x = Input.GetAxisRaw("Horizontal");
        _movement.y = Input.GetAxisRaw("Vertical");

        bool isMoving = _movement.sqrMagnitude > 0.01f;
        _animator.SetBool(IsMoving, isMoving);

        if (_movement.x > 0)
            spriteRenderer.flipX = false;
        else if (_movement.x < 0)
            spriteRenderer.flipX = true;

        if (Input.GetKeyUp(KeyCode.B))
        {
            SetCostume("Base");
        }

        if (Input.GetKeyUp(KeyCode.N))
        {
            SetCostume("MetalKnight");
        }

        if (Input.GetKeyUp(KeyCode.M))
        {
            SetCostume("RedKnight");
        }
        
        if (Input.GetKeyUp(KeyCode.O))
        {
            playerXp.AddXp(2.5f);
        }
        
        if (Input.GetKeyUp(KeyCode.P))
        {
            playerXp.RemoveXp(2.5f);
        }

        if (!Input.GetMouseButtonUp(0)) return;
        Vector3 mouseWorldLocation = _cam.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldLocation.z = 0;
        spriteRenderer.flipX = mouseWorldLocation.x < transform.position.x;
        _animator.SetTrigger(Attacking);
    }

    private void FixedUpdate()
    {
        _rb.linearVelocity = _movement.normalized * moveSpeed;
    }

    private IEnumerator Respawn()
    {
        transform.position = _startPosition;
        Color c = spriteRenderer.color;
        for (int i = 0; i < 2; i++)
        {
            for (float j = 0f; j < 0.9f; j += 0.1f)
            {
                c.a = j;
                spriteRenderer.color = c;
                yield return new WaitForSeconds(0.05f);
            }
            for (float j = 0.9f; j > 0f; j -= 0.1f)
            {
                c.a = j;
                spriteRenderer.color = c;
                yield return new WaitForSeconds(0.05f);
            }
        }
        c.a = 1f;
        spriteRenderer.color = c;
    }

    public void DeathTrigger()
    {
        _animator.SetTrigger(Dead);
        StartCoroutine(Respawn());
    }

    public void RunHitAnimation()
    {
        _animator.SetTrigger(Hit);
    }

    private void SetCostume(string costume)
    {
        switch (costume)
        {
            case "Base":
                for (int i = 0; i < _animator.layerCount; i++)
                {
                    _animator.SetLayerWeight(i, _animator.GetLayerName(i) == "Base Layer" ? 1f : 0f);
                }
                transform.localScale = new Vector3(4f, 4f, 4f);
                break;
            case "MetalKnight":
                for (int i = 0; i < _animator.layerCount; i++)
                {
                    _animator.SetLayerWeight(i, _animator.GetLayerName(i) == "Upgrade 1 Layer" ? 1f : 0f);
                }
                transform.localScale = new Vector3(3.5f, 3.5f, 3.5f);
                break;
            case "RedKnight":
                for (int i = 0; i < _animator.layerCount; i++)
                {
                    _animator.SetLayerWeight(i, _animator.GetLayerName(i) == "Upgrade 2 Layer" ? 1f : 0f);
                }
                transform.localScale = new Vector3(3f, 3f, 3f);
                break;
        }
    }

    public void ToggleHitColor()
    {
        var currentColor = spriteRenderer.color;
        spriteRenderer.color = currentColor == Color.white ? _initialColor : Color.white;
    }
}
