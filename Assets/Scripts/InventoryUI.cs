using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    Inventory inventory;
    InventorySlot[] slots;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventory = Inventory.instance;
        slots = GetComponentsInChildren<InventorySlot>();

        if (inventory == null)
        {
            Debug.LogWarning("InventoryUI could not find an Inventory instance.");
            return;
        }

        inventory.onItemChangedCallback += UpdateUI;
        UpdateUI();
    }

    void OnDestroy()
    {
        if (inventory != null)
            inventory.onItemChangedCallback -= UpdateUI;
    }

    void UpdateUI()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (i < inventory.items.Count)
            {
                slots[i].AddItem(inventory.items[i]);
            }
            else
            {
                slots[i].ClearSlot();
            }
        }
    }
}
