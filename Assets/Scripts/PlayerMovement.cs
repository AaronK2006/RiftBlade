using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    private static readonly int IsMoving = Animator.StringToHash("isMoving");
    private static readonly int IsHigher = Animator.StringToHash("isHigher");
    [SerializeField] private float moveSpeed = 3f;

    private Rigidbody2D _rb;
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;
    private Vector2 _movement;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }


    private void Update()
    {
        _movement.x = Input.GetAxisRaw("Horizontal");
        _movement.y = Input.GetAxisRaw("Vertical");

        
        bool isHigher = false;
        //Temp state toggle using key
        if (Input.GetKey(KeyCode.RightShift))
        {
            isHigher = !isHigher;
        }
        _animator.SetBool(IsHigher, isHigher);

        bool isMoving = _movement.sqrMagnitude > 0.01f;
        _animator.SetBool(IsMoving, isMoving);

        if (_movement.x > 0)
            _spriteRenderer.flipX = false;
        else if (_movement.x < 0)
            _spriteRenderer.flipX = true;
    }

    private void FixedUpdate()
    {
        _rb.linearVelocity = _movement.normalized * moveSpeed;
    }
}
