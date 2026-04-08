using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 80;
    [SerializeField] private HUDManager hudManager;
    
    private Animator _animator;
    private static readonly int Hit = Animator.StringToHash("Hit");
    private int _damageIncrements;
    private int _damageAmt;
    private int _currentHealth;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _currentHealth = maxHealth;
        if (hudManager != null)
        {
            hudManager.UpdateHP(7);
            hudManager.UpdateHealthText(_currentHealth, maxHealth);
        }
    }

    public void TakeDamage(int damage)
    {
        Debug.Log("DAMAGE TAKEN: " + damage);
        _animator.SetTrigger(Hit);
        _currentHealth -= damage;
        Debug.Log(_currentHealth);
        _damageIncrements += damage;
        Debug.Log(_damageIncrements);

        if (_damageIncrements >= 10)
        {
            _damageIncrements -= 10;
            int hpSegments = Mathf.RoundToInt((float)_currentHealth / maxHealth * 7);
            hudManager.UpdateHP(hpSegments);
            hudManager.UpdateHealthText(_currentHealth, maxHealth);
        }
    }
    
    public void Heal(int amount)
    {
        _currentHealth = Mathf.Min(_currentHealth + amount, maxHealth);
    
        // recalculate how many HP segments to show based on current health
        int hpSegments = Mathf.RoundToInt((float)_currentHealth / maxHealth * 7);
        if (hudManager != null)
        {
            hudManager.UpdateHP(hpSegments);
            hudManager.UpdateHealthText(_currentHealth, maxHealth);
        }
    }

    public void IncreaseMaxHealth(int amount)
    {
        maxHealth += amount;
        _currentHealth += amount;

        int hpSegments = Mathf.RoundToInt((float)_currentHealth / maxHealth * 7);
        if (hudManager != null)
        {
            hudManager.UpdateHP(hpSegments);
            hudManager.UpdateHealthText(_currentHealth, maxHealth);
        }
    }

}
