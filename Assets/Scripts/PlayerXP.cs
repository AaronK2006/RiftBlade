using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerXP : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Sprite[] sprites;
    private SpriteRenderer _spriteRenderer;
    public float currentXp;
    void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        if (SceneManager.GetActiveScene().name == "Level-0")
        {
            _spriteRenderer.sprite = sprites[0];
        }
    }

    public void AddXp(float xp)
    {
        currentXp += xp;
        UpdatePlayerXp();
    }

    public void RemoveXp(float xp)
    {
        currentXp -= xp;
        UpdatePlayerXp();
    }

    public void SetXpLevel(float xp)
    {
        int xpLevel = Mathf.FloorToInt(currentXp / 11);
        _spriteRenderer.sprite = sprites[xpLevel];
    }

    private void UpdatePlayerXp()
    {
        if (currentXp < 122)
        {
            int xpLevel = Mathf.FloorToInt(currentXp / 11);
            _spriteRenderer.sprite = sprites[xpLevel];
        }
    }
}
