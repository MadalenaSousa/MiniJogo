using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
public class Item : ScriptableObject
{
    new public string name = "New Item"; // The name of the item
    public Sprite icon = null; // The icon representing the item in the UI
    public bool isDefaultItem = false;
}
