using UnityEngine;
using UnityEngine.UI;

public class HUDManager : MonoBehaviour
{
    [Header("HP Bar")]
    public Image hpBarImage;
    public Sprite[] hpBarFrames;
    [SerializeField] private PlayerMovement player;

    private int maxHP = 7;
    private int currentHP = 7;

    void Start()
    {
        UpdateHP(currentHP);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.U))
        {
            UpdateHP(currentHP - 1);
        }
        
        if (currentHP <= 0)
        {
            player.DeathTrigger();
            resetHealth();
            
        }
    }

    public void UpdateHP(int newHP)
    {
        currentHP = Mathf.Clamp(newHP, 0, maxHP);

        if (hpBarFrames.Length > 0)
        {
            float pct = (float)currentHP / maxHP;
            int frameIndex = (hpBarFrames.Length - 1) - Mathf.RoundToInt(pct * (hpBarFrames.Length - 1));
            hpBarImage.sprite = hpBarFrames[frameIndex];
        }
    }

    private void resetHealth()
    {
        currentHP = maxHP;
        hpBarImage.sprite = hpBarFrames[0];
    }
    
    
}