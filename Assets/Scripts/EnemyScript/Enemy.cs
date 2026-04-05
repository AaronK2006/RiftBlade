using UnityEngine;

public abstract class Enemy : MonoBehaviour
{
    public int health = 100;
    protected Animator animator;
    protected bool isDead = false;

    protected void Start()
    {
        animator = GetComponent<Animator>();
    }

    public abstract void Move();
    public abstract void Attack();

    public virtual void TakeDamage(int damage)
    {
        if (isDead) return;

        health -= damage;
        Debug.Log(gameObject.name + " took " + damage + " damage. HP: " + health);

        if (health <= 0)
        {
            Die();
        }
    }

    public virtual void Die()
    {
        isDead = true;
        GetComponent<Collider2D>().enabled = false;
        animator.SetTrigger("Death");
        Destroy(gameObject, 2f);
    }
}