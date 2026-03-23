using UnityEngine;
using UnityEngine.UI;

public class HUDManager : MonoBehaviour
{
    [Header("HP Bar")]
    public Image hpBarImage;
    public Sprite[] hpBarFrames;

    private int maxHP = 7;
    private int currentHP = 7;

    void Start()
    {
        UpdateHP(currentHP);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            UpdateHP(currentHP - 1);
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
}