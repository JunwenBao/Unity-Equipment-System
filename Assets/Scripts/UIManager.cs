using UnityEngine;
using System.Collections.Generic;

public enum UIType
{
    Inventory,
    Settings,
    Pause,
    QuitConfirm
}

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Assign Panels")]
    public GameObject inventoryUI;
    public GameObject settingsUI;
    //public GameObject pauseUI;
    //public GameObject quitConfirmUI;

    private Dictionary<UIType, GameObject> uiDict = new Dictionary<UIType, GameObject>();

    private UIType? currentUI = null;

    private void Awake()
    {
        Instance = this;

        uiDict.Add(UIType.Inventory, inventoryUI);
        uiDict.Add(UIType.Settings, settingsUI);
        //uiDict.Add(UIType.Pause, pauseUI);
        //uiDict.Add(UIType.QuitConfirm, quitConfirmUI);

        CloseAll();
    }

    private void Update()
    {
        // Tab 打开/关闭背包
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleUI(UIType.Inventory);
        }

        // Esc 打开设置 OR 关闭当前界面
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (currentUI == UIType.Settings)
                CloseUI(UIType.Settings);
            else
                ToggleUI(UIType.Settings);
        }
    }

    public void ToggleUI(UIType ui)
    {
        if (currentUI == ui)
            CloseUI(ui);
        else
            OpenUI(ui);
    }

    public void OpenUI(UIType ui)
    {
        CloseAll(); // 任何情况下，保持单 UI 打开

        uiDict[ui].SetActive(true);
        currentUI = ui;

        Time.timeScale = 0; // 暂停游戏
    }

    public void CloseUI(UIType ui)
    {
        uiDict[ui].SetActive(false);
        currentUI = null;

        Time.timeScale = 1; // 恢复游戏
    }

    public void CloseAll()
    {
        foreach (var kv in uiDict)
            kv.Value.SetActive(false);

        currentUI = null;
        Time.timeScale = 1;
    }
}