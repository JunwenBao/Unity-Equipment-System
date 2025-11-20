using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ItemDescriptionPanel : MonoBehaviour
{
    public TMP_Text nameText;
    public TMP_Text descriptionText;
    public Image icon;

    public void Show(ItemInstance instance)
    {
        icon.sprite = instance.itemSO.icon;
        nameText.text = instance.itemSO.itemName;
        descriptionText.text = instance.itemSO.description;
    }
}