using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class Loot : MonoBehaviour
{
    public ItemSO itemSO;
    public SpriteRenderer sr;
    public Animator anim;

    public static event Action<ItemSO, int> OnItemLooted;

    public int quantity;

    private bool _picked;

    private void OnValidate()
    {
        if (itemSO == null)
            return;

        sr.sprite = itemSO.icon;
        this.name = itemSO.itemName;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (_picked) return;
        Debug.Log("Loot trigger fired");
        if (collision.CompareTag("Player"))
        {
            _picked = true;
            anim.Play("LootPickup");
            OnItemLooted?.Invoke(itemSO, quantity);
            Destroy(gameObject, .5f);
        }
    }
}