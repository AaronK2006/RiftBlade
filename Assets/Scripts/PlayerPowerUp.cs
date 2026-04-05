using UnityEngine;

public class PlayerPowerUp : MonoBehaviour
{
    public Sprite[] powerUpSprites = new Sprite[4];

    public int baseDamage = 10;
    public int boostedDamage = 25;

    [HideInInspector] public int currentDamage;

    private int currentLevel = 0;
    private bool powerUpActive = false;
    private float powerUpTimer = 0f;
    private float powerUpDuration = 10f;

    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        currentDamage = baseDamage;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && currentLevel > 0 && !powerUpActive)
        {
            ActivatePowerUp(currentLevel - 1);
        }

        if (powerUpActive)
        {
            powerUpTimer -= Time.deltaTime;
            if (powerUpTimer <= 0f)
            {
                DeactivatePowerUp();
            }
        }
    }

    public void LevelUp()
    {
        if (currentLevel < 5)
        {
            currentLevel++;
            Debug.Log("Leveled up! Now level: " + currentLevel);
        }
    }

    private void ActivatePowerUp(int index)
    {
        if (index >= 0 && index < powerUpSprites.Length)
        {
            sr.sprite = powerUpSprites[index];
            currentDamage = boostedDamage;
            powerUpActive = true;
            powerUpTimer = powerUpDuration;
            Debug.Log("PowerUp " + (index + 1) + " activated! Damage boosted to " + currentDamage);
        }
    }

    private void DeactivatePowerUp()
    {
        currentDamage = baseDamage;
        powerUpActive = false;
        powerUpTimer = 0f;
        sr.sprite = null;
        Debug.Log("PowerUp expired. Damage back to " + currentDamage);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Enemy enemy = other.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(currentDamage);
            }
        }
    }
}