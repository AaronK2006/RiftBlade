using UnityEngine;

public enum ItemType { Consumable, Armor, Sword, StrengthPotion, Shard, Gold }

[CreateAssetMenu(fileName = "New Item")]
public class ItemSO : ScriptableObject
{
    public string itemName;
    public string itemDescription;
    public Sprite icon;

    public bool isGold;
    public bool isShard;

    [Header("Glow")]
    public bool glow;
    [ColorUsage(showAlpha: true, hdr: true)] public Color glowColor = Color.white;
    [Range(0f, 10f)] public float glowIntensity = 1f;
    public float glowRadius = 1f;

    [Header("Stats")]
    public int currentHealth;
    public int maxHealth;
    public int speed;
    public int damage;

    [Header("Item Type")]
    public ItemType itemType;

    [Header("For Temporary Items")]
    public float duration;
}