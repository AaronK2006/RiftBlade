using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUDManager : MonoBehaviour
{
    [Header("HP Bar")]
    public Image hpBarImage;
    public Sprite[] hpBarFrames;
    private TMP_Text healthText;
    [SerializeField] private PlayerMovement player;
    
    [Header("Screen Prompt")]
    public GameObject screenPrompt;
    public TextMeshProUGUI screenPromptText;

    private int maxHP = 7;
    public int currentHP = 7;

    private GreeterNPC _currentOwner;

    void Start()
    {
        healthText = GameObject.Find("HealthText")?.GetComponent<TMP_Text>();
        UpdateHP(currentHP);
        HidePrompt(null);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.U) )
        {
            UpdateHP(currentHP - 1);
          
        }
        
        if (currentHP <= 0)
        {
            player.DeathTrigger();
            ResetHealth();
            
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

    public void UpdateHealthText(int current, int max)
    {
        if (healthText != null)
            healthText.text = current + " / " + max;
    }

    public void ShowPrompt(GreeterNPC owner, string promptText)
    {
        _currentOwner = owner;
        screenPromptText.text = promptText;
        screenPrompt.SetActive(true);
    }

    public void HidePrompt(GreeterNPC owner)
    {
        if (owner && _currentOwner != owner) return;

        if (_currentOwner == owner || !owner)
        {
            _currentOwner = null;
            screenPrompt.SetActive(false);
        }
    }

    public bool IsOwner(GreeterNPC owner)
    {
        return _currentOwner == owner;
    }

    private void ResetHealth()
    {
        currentHP = maxHP;
        hpBarImage.sprite = hpBarFrames[0];
    }
    
    
}