using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New item")]
public class ItemSO : ScriptableObject
{
    public string itemName;
    public string itemDescription;
    public Sprite icon;

    public bool isGold;
    public bool isShard;

    [Header("Glow")] 
    public bool glow;

    [ColorUsage(true, true)] public Color glowColor = Color.white;
    [Range(0f, 10f)] public float glowIntensity = 1f;
    public float glowRadius = 1f;
    
    

    [Header("Stats")] public int currentHealth;
    public int maxHealth;
    public int speed;
    public int damage;

    [Header("For Temporary Items")] public float duration;

}
