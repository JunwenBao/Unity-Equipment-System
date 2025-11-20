using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public List<ItemInstance> items = new List<ItemInstance>();
    public int slotCount = 20;

    public bool AddItem(ItemSO so, int quantity)
    {
        // 1. ³¢ÊÔ¶Ñµþ
        foreach (var item in items)
        {
            if (item.itemSO == so && item.quantity < so.maxStack)
            {
                int canAdd = so.maxStack - item.quantity;
                int addAmount = Mathf.Min(canAdd, quantity);

                item.quantity += addAmount;
                quantity -= addAmount;

                if (quantity <= 0)
                    return true;
            }
        }

        // 2. ³¢ÊÔ·ÅÈë¿Õ²Û
        if (items.Count < slotCount)
        {
            int addAmount = Mathf.Min(so.maxStack, quantity);
            items.Add(new ItemInstance(so, addAmount));
            quantity -= addAmount;

            return quantity <= 0;
        }

        return false;
    }

    public bool UseItem(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= items.Count) return false;

        ItemInstance instance = items[slotIndex];

        bool usable = instance.itemSO.Use();
        if (!usable) return false;

        instance.quantity--;

        if (instance.quantity <= 0)
            items.RemoveAt(slotIndex);

        return true;
    }
}