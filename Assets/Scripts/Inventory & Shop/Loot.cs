using UnityEngine;

using System;
using System.Collections;
using System.Collections.Generic;

public class Loot : MonoBehaviour
{
   public ItemSO itemSO; // reference to scriptable object created
   public SpriteRenderer sr; // giving access to our srite renderer
   public Animator anim;
   public static event Action<ItemSO, int> OnItemLooted;
   //static = this variable belongs to the class --> other scripts will see it but they don't need to know about this loot specifically
   //event = notification system that other sripts can subscribe to
   //Action --> lets us choose what parameters to pass along.

   public int quantity;

   private void OnValidate() // This gets called anytime you make changes in the inspector
   //(Which makes it ideal for updating the visual identity of outLoot)
   {
      if (itemSO == null) // null check = if we have not yet assigned an itemSO the rest of the method will not try to run 
         return;

      sr.sprite = itemSO.icon; // sr.sprite= updates the loot sprite to match the icon we set up in our ItemSO
      this.name = itemSO.itemName; // this.name changes the name of the gaemObject in the hierarchy

   }

   private void OnTriggerEnter2D(Collider2D collision)
   {
      if (collision.CompareTag("Player"))
      {
         anim.Play("LootPickup");
         OnItemLooted?.Invoke(itemSO, quantity); // so here we're sending out the message IF there's a listener. --> the if is the question mark
         Destroy(gameObject, .5f); // 20 frames is a third of a second --> 1 second  =  60 frames --> we're making it 50 frames so 0.5 so we have time for the animation to roll out b4 the object is destroyed
      }
   }
}
