using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using System;

public class ItemSlot : MonoBehaviour, IPointerClickHandler
{
    public Image icon;
    public TMP_Text quantityText;

    private ItemInstance instance;

    public Action onLeftClick;
    public Action onDoubleLeftClick;
    public Action onRightClick;
    public Action<ItemSlot> onSelect;     // 新增：告诉 InventoryPanel 谁被选中了

    private float lastClickTime;

    public Sprite emptySprite;  // 你需要在 Inspector 里拖一个空图标

    public GameObject selectedShader;  // 高亮

    public void Setup(ItemInstance i)
    {
        instance = i;
        icon.sprite = i.itemSO.icon;
        icon.color = Color.white;

        quantityText.text = i.quantity.ToString();
        quantityText.enabled = i.quantity > 1;
    }

    public void Clear()
    {
        instance = null;

        icon.sprite = emptySprite;
        icon.color = new Color(1, 1, 1, 0.3f); // 半透明效果（可选）

        quantityText.enabled = false;

        // 清空事件绑定防止旧逻辑残留
        onLeftClick = null;
        onRightClick = null;
        onDoubleLeftClick = null;

        selectedShader.SetActive(false);  // 清空 Slot 时也取消高亮
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (instance == null) return; // 空 Slot 不处理点击

        if (Time.time - lastClickTime < 0.25f)
        {
            onDoubleLeftClick?.Invoke();
            return;
        }
        lastClickTime = Time.time;

        if (eventData.button == PointerEventData.InputButton.Left)
        {
            onLeftClick?.Invoke();
            onSelect?.Invoke(this);  // 通知 InventoryPanel：我被选中了
        }

        if (eventData.button == PointerEventData.InputButton.Right)
            onRightClick?.Invoke();
    }

    public void SetHighlight(bool active)
    {
        selectedShader.SetActive(active);
    }
}