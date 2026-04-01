using UnityEngine;

public class PlayerHitbox : MonoBehaviour
{
    [SerializeField] PlayerMovement playerMovement;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            playerMovement.RunHitAnimation();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("EnemyAttackCollider"))
        {
            playerMovement.RunHitAnimation();
        }
    }
}
