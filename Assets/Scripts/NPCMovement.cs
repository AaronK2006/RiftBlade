using UnityEngine;


public class NPCMovement : MonoBehaviour
{
    public float boundarySizeX = 4f;

    public float boundarySizeY = 6f;

    public float moveSpeed = 2f;

    //How close to the random target before picking a new one."
    private float arrivalDistance = 0.15f;

    //For debugging, draws the walk rectangle in the Scene view when this object is selected.
    private bool drawBoundaryGizmo = true;

    [Header("Facing")]
    [Tooltip("If empty, uses SpriteRenderer on this object or in children.")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Tooltip("Ignore tiny horizontal offset to target (reduces flip jitter near targets).")]
    [SerializeField] private float horizontalFacingThreshold = 0.02f;

    private Vector2 startPosition;
    private Vector2 currentTarget;
    private bool movementEnabled;
    private bool? _facingLeft;

    void Start()
    {
        startPosition = transform.position;
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>() ?? GetComponentInChildren<SpriteRenderer>(true);
    }

    void Update()
    {
        if (!movementEnabled)
            return;

        //So the NPC will face the direction its walking towards
        UpdateFacingTowardTarget();

        transform.position = Vector2.MoveTowards(transform.position, currentTarget, moveSpeed * Time.deltaTime);

        if (Vector2.Distance(transform.position, currentTarget) <= arrivalDistance)
            PickRandomTargetInsideBounds();
    }

    // Mirrors on X when horizontal movement direction (toward current target) changes same convention as PlayerMovement (left = flipX true).
    private void UpdateFacingTowardTarget()
    {
        if (spriteRenderer == null)
            return;

        float dx = currentTarget.x - transform.position.x;
        if (Mathf.Abs(dx) < horizontalFacingThreshold)
            return;

        bool faceLeft = dx < 0f;
        if (_facingLeft == faceLeft)
            return;

        _facingLeft = faceLeft;
        spriteRenderer.flipX = faceLeft;
    }

    
    /// Call when dialogue is done in NPCInteraction script.
    public void UnlockMovement()
    {
        if (movementEnabled)
            return;

        movementEnabled = true;
        PickRandomTargetInsideBounds();
    }

    // Picks a random point inside the rectangle centered on startPosition.
    private void PickRandomTargetInsideBounds()
    {
        float halfX = boundarySizeX * 0.5f;
        float halfY = boundarySizeY * 0.5f;

        currentTarget = new Vector2(
            Random.Range(startPosition.x - halfX, startPosition.x + halfX),
            Random.Range(startPosition.y - halfY, startPosition.y + halfY)
        );
    }

    // Clamps a world position to the NPC boundary (same math as the random target).
    public Vector2 ClampToBoundary(Vector2 worldPosition)
    {
        float halfX = boundarySizeX * 0.5f;
        float halfY = boundarySizeY * 0.5f;
        return new Vector2(
            Mathf.Clamp(worldPosition.x, startPosition.x - halfX, startPosition.x + halfX),
            Mathf.Clamp(worldPosition.y, startPosition.y - halfY, startPosition.y + halfY)
        );
    }

    private void OnDrawGizmosSelected()
    {
        if (!drawBoundaryGizmo)
            return;

        Vector2 center = Application.isPlaying ? startPosition : (Vector2)transform.position;
        float halfX = boundarySizeX * 0.5f;
        float halfY = boundarySizeY * 0.5f;

        Vector3 bl = new Vector3(center.x - halfX, center.y - halfY, 0f);
        Vector3 br = new Vector3(center.x + halfX, center.y - halfY, 0f);
        Vector3 tr = new Vector3(center.x + halfX, center.y + halfY, 0f);
        Vector3 tl = new Vector3(center.x - halfX, center.y + halfY, 0f);

        Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.9f);
        Gizmos.DrawLine(bl, br);
        Gizmos.DrawLine(br, tr);
        Gizmos.DrawLine(tr, tl);
        Gizmos.DrawLine(tl, bl);
    }
}
