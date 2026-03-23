using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    private static readonly int IsMoving = Animator.StringToHash("isMoving");
    private static readonly int IsHigher = Animator.StringToHash("isHigher");
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private GameObject changeMenu;

    private Rigidbody2D _rb;
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;
    private Vector2 _movement;
    private bool isHigher = false;

    private void Awake()
    {
        changeMenu.SetActive(false);
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }


    private void Update()
    {
        _movement.x = Input.GetAxisRaw("Horizontal");
        _movement.y = Input.GetAxisRaw("Vertical");
        _animator.SetBool(IsHigher, isHigher);

        bool isMoving = _movement.sqrMagnitude > 0.01f;
        _animator.SetBool(IsMoving, isMoving);

        if (_movement.x > 0)
            _spriteRenderer.flipX = false;
        else if (_movement.x < 0)
            _spriteRenderer.flipX = true;

        if (Input.GetKeyUp(KeyCode.Tab))
        {
            isHigher = true;
            changeMenu.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    private void FixedUpdate()
    {
        _rb.linearVelocity = _movement.normalized * moveSpeed;
    }
}
