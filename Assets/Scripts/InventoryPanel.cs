using System.Collections.Generic;
using UnityEngine;

public class InventoryPanel : MonoBehaviour
{
    public InventoryManager inventory;
    public ItemSlot slotPrefab;
    public Transform slotParent;

    public ItemDescriptionPanel descriptionPanel;

    public int slotCount = 16;    // 你要的固定数量

    private List<ItemSlot> slots = new List<ItemSlot>();

    private ItemSlot currentSelectedSlot = null; // 保存当前高亮的 slot

    private void Awake()
    {
        CreateFixedSlots();
    }

    private void OnEnable()
    {
        Refresh();
    }

    private void CreateFixedSlots()
    {
        // 如果已经创建过，就不要重复创建
        if (slots.Count > 0) return;

        for (int i = 0; i < slotCount; i++)
        {
            ItemSlot s = Instantiate(slotPrefab, slotParent);
            slots.Add(s);
        }
    }

    public void Refresh()
    {
        for (int i = 0; i < slots.Count; i++)
        {
            ItemSlot slot = slots[i];

            if (i < inventory.items.Count)
            {
                int index = i;
                ItemInstance item = inventory.items[index];

                slot.Setup(item);

                // 设置点击事件
                slot.onLeftClick = () =>
                {
                    descriptionPanel.Show(inventory.items[index]);
                };

                slot.onDoubleLeftClick = () =>
                {
                    if (inventory.UseItem(index))
                        Refresh();
                };

                slot.onRightClick = () =>
                {
                    DropItem(inventory.items[index]);
                    inventory.items.RemoveAt(index);
                    Refresh();
                };

                // 选中事件（高亮）
                slot.onSelect = OnSlotSelected;
            }
            else
            {
                slot.Clear(); // 显示为空 Slot
            }
        }
    }

    private void OnSlotSelected(ItemSlot selected)
    {
        // 清除旧的高亮
        if (currentSelectedSlot != null)
            currentSelectedSlot.SetHighlight(false);

        // 设置新的高亮
        currentSelectedSlot = selected;
        currentSelectedSlot.SetHighlight(true);
    }

    private void DropItem(ItemInstance instance)
    {
        ItemPickup.Drop(instance.itemSO, 1, Vector3.zero);
    }
}