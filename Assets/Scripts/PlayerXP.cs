using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerXP : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Sprite[] sprites;
    private SpriteRenderer _spriteRenderer;
    public float currentXp;
    private int _level = 1;
    public int Level
    {
        get => _level;
    }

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
        else
        {
            LevelUp();
            _spriteRenderer.sprite = sprites[0];
            _level++;
        }
    }

    private void LevelUp()
    {
        currentXp = 0;
        StartCoroutine(LevelUpAnimation());
    }

    private IEnumerator LevelUpAnimation()
    {
        //TODO: Add Level UP Message on screen on HUD?
        Color initial = _spriteRenderer.color;
        Color c = Color.yellowNice;
        for (int i = 0; i < 2; i++)
        {
            for (float j = 0f; j < 0.9f; j += 0.1f)
            {
                c.a = j;
                _spriteRenderer.color = c;
                yield return new WaitForSeconds(0.05f);
            }
            for (float j = 0.9f; j > 0f; j -= 0.1f)
            {
                c.a = j;
                _spriteRenderer.color = c;
                yield return new WaitForSeconds(0.05f);
            }
        }
        c.a = 1f;
        _spriteRenderer.color = initial;
    }
}
