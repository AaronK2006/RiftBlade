using System;
using UnityEngine;

public class AttackPointHelper : MonoBehaviour
{   
    [Header("Player Object")]
    [SerializeField] private PlayerMovement player;
    [Header("Offsets")]
    [SerializeField] private Vector3 leftOffsetDistance = new(-0.5f, 0f, 0f);
    [SerializeField] private Vector3 rightOffsetDistance = new(0.5f, 0f, 0f);
    
    
    private void LateUpdate()
    {
        
        transform.position = player.transform.position + (player.GetSpriteRenderer().flipX ? leftOffsetDistance : rightOffsetDistance);
    }
}
