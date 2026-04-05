using UnityEngine;

public class EnemyAttackHelper : MonoBehaviour
{
    [Header("Player Object")]
    [SerializeField] private EnemyBehaviour enemy;
    [Header("Offsets")]
    [SerializeField] private Vector2 leftOffsetDistance = new(-0.1f, 0f);
    [SerializeField] private Vector2 rightOffsetDistance = new(0.1f, 0f);
    private void LateUpdate()
    {
        transform.localPosition = enemy.GetSpriteRenderer().flipX ? leftOffsetDistance : rightOffsetDistance;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
