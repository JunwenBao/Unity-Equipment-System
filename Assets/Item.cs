using UnityEngine;

public class Item : MonoBehaviour
{
    public string itemName;
    public int quantity;
    public Sprite sprite;
    [TextArea] public string itemDescription;
    private InventoryManager inventoryManager;

    private void Start()
    {
        inventoryManager = GameObject.Find("Inventory - Canvas").GetComponent<InventoryManager>();
    }

    private void OnMouseDown()
    {
        Debug.Log("你点击了这个物体！");

        int leftOverItems = inventoryManager.AddItem(itemName, quantity, sprite, itemDescription);
        
        if(leftOverItems <= 0) Destroy(gameObject); // 如果物品全都能存进背包，直接销毁该物品即可
        else quantity = leftOverItems;              // 否则，物品的数量变为没存进去的数量
    }
}