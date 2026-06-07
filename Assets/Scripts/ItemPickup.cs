using System;
using UnityEngine;

public class ItemPickup : Interactable
{
    public Item item; // The item that this pickup represents
    public FlowerColor color;

    public static event Action<FlowerColor> OnItemPickedUp;

    public override void Interact()
    {
        base.Interact();

        Debug.Log("Picked up " + item.name);
        Inventory.instance.AddItem(item); // Add the item to the player's inventory
        OnItemPickedUp?.Invoke(color);

        Destroy(gameObject); // Remove the item from the scene after picking it up
    }
}
