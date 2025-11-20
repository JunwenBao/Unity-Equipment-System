using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public ItemSO itemSO;
    public int quantity = 1;

    public static void Drop(ItemSO so, int qty, Vector3 pos)
    {
        GameObject go = new GameObject("Dropped-" + so.itemName);
        ItemPickup pickup = go.AddComponent<ItemPickup>();
        pickup.itemSO = so;
        pickup.quantity = qty;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = so.icon;

        go.AddComponent<BoxCollider2D>();
        go.transform.position = pos;
    }

    private void OnMouseDown()
    {
        InventoryManager inv = FindObjectOfType<InventoryManager>();
        if (inv.AddItem(itemSO, quantity))
            Destroy(gameObject);
    }
}