using System;
using UnityEngine;

public class AttackPointHelper : MonoBehaviour
{   
    [Header("Player Object")]
    [SerializeField] private PlayerMovement player;
    [Header("Offsets")]
    [SerializeField] private Vector2 leftOffsetDistance = new(-0.5f, 0f);
    [SerializeField] private Vector2 rightOffsetDistance = new(0.5f, 0f);
    private void LateUpdate()
    {
        Vector2 playerPos = player.transform.position;
        transform.position = player.GetSpriteRenderer().flipX 
            ? playerPos + rightOffsetDistance 
            : playerPos + leftOffsetDistance;
    }
}
