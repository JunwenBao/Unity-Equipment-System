[System.Serializable]
public class ItemInstance
{
    public ItemSO itemSO;
    public int quantity;

    public ItemInstance(ItemSO so, int amount)
    {
        itemSO = so;
        quantity = amount;
    }
}