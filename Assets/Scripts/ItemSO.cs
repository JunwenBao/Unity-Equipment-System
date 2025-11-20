using UnityEngine;

public enum StatToChange
{
    None,
    Health,
    Mana
};

[CreateAssetMenu(menuName = "Items/Item")]
public class ItemSO : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    [TextArea] public string description;

    public int maxStack = 99;

    public StatToChange statToChange = new StatToChange();
    public int amountToChangeState;

    /// <summary>
    /// 使用物品：这里要判断这个物品是否能够被使用，比如装备能否装备，血药能否加血
    /// </summary>
    /// <returns>物品是否可以使用</returns>
    public bool Use()
    {
        Debug.Log($"使用物品{itemName}");
        return true;
    }
}