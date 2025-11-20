using UnityEngine;

public enum StatToChange
{
    None = 0,
    Health,
    Mana
};

public class InventoryManager : MonoBehaviour
{
    public GameObject inventoryMenu;
    private bool menuActivted;
    public ItemSlot[] itemSlots;

    public ItemSO[] itemSOs;

    private void Start()
    {
        
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Tab) && menuActivted)
        {
            Time.timeScale = 1;
            inventoryMenu.SetActive(false);
            menuActivted = false;
        }
        else if (Input.GetKeyDown(KeyCode.Tab) && !menuActivted)
        {
            Time.timeScale = 0;
            inventoryMenu.SetActive(true);
            menuActivted = true;
        }
    }

    /// <summary>
    /// 使用一个物品
    /// </summary>
    /// <param name="itemName">是否能使用某个物品</param>
    /// <returns></returns>
    public bool UseItem(string itemName)
    {
        for(int i = 0; i < itemSOs.Length; i++)
        {
            if (itemSOs[i].itemName == itemName)
            {
                bool useable = itemSOs[i].UseItem();
                return useable;
            }
        }

        return false;
    }

    public int AddItem(string itemName, int quantity, Sprite sprite, string itemDescription)
    {
        // 1. 先找可堆叠格子
        for (int i = 0; i < itemSlots.Length; i++)
        {
            if (!itemSlots[i].isFull &&
                itemSlots[i].itemName == itemName &&
                itemSlots[i].quantity > 0)
            {
                quantity = itemSlots[i].AddItem(itemName, quantity, sprite, itemDescription);
                if (quantity <= 0) return 0;
            }
        }

        // 2. 再找空格子
        for (int i = 0; i < itemSlots.Length; i++)
        {
            if (itemSlots[i].quantity == 0)
            {
                return itemSlots[i].AddItem(itemName, quantity, sprite, itemDescription);
            }
        }

        // 没地方放了
        return quantity;
    }


    public void DeselectAllSlots()
    {
        for(int i = 0; i < itemSlots.Length; i++)
        {
            itemSlots[i].selectedShader.SetActive(false);
            itemSlots[i].thisItemSelected = false;
        }
    }
}