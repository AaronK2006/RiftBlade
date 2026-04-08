using UnityEngine;

public enum ItemType { Consumable, Armor, Weapon, StrengthPotion, SpeedPotion, Shard, Gold }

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
    public int maxStackSize = 30;

    [Header("Item Type")]
    public ItemType itemType;

    [Header("Visual Upgrade")]
    public int visualLayerIndex = 0; // Animator layer index this armor activates (0 = none)

    [Header("Buff Settings")]
    // If true, damage and speed changes revert after duration seconds
    public bool isTemporary;
    public float duration;
}