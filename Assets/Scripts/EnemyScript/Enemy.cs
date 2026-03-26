using UnityEngine;

public abstract class Enemy : MonoBehaviour // Base class for all enemy types
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    int health = 100;
    public abstract void Move(); // How it'll move, to be implemented by derived classes


    public abstract void TakeDamage(int damage); // Health management, to be implemented by derived classes
    
    public abstract void Die(); // What happens when the enemy dies, to be implemented by derived classes

    public abstract void Attack(); // How it'll attack, to be implemented by derived classes

}
