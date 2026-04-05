using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New item")]
public class ItemSO : ScriptableObject // information containers --> informatin containrs holding data that we can then load into our prefabs
{
    public string itemName;
    [TextArea] public string itemDescription;
    public Sprite icon; // 
    
    [Header("Stats")] 
    public int currentHealth;
    public int maxHealth;
    public int speed;
    public int damage;

    [Header("For Temporary Items")] 
    public float duration;


}
