using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
/// <summary>
/// 背包面板
/// </summary>
public class BagPanel : BasePanel
{
    public TextMeshProUGUI GlodText;
    public BagSlot[] bagSlots;
    public BagSlot[] quickSlots;
    public Button btnQuit;

    public override void Init()
    {
        btnQuit.onClick.AddListener(()=>
        {
            UIManager.Instance.HidePanel<BagPanel>();
            for (int i = 0; i < bagSlots.Length; i++)
                if (bagSlots[i] != null)
                    bagSlots[i].SlotIndex = i;
            for (int i = 0; i < quickSlots.Length; i++)
                if (quickSlots[i] != null)
                    quickSlots[i].SlotIndex = i;
        });
    }
    public override void ShowMe()
    {
        base.ShowMe();
        Refresh();
    }
    /// <summary>
    /// 刷新面板，金币和格子都刷新
    /// </summary>
    public void Refresh()
    {
        GlodText.text=InventoryManager.Instance.gold.ToString();
        for (int i = 0; i < bagSlots.Length && i < InventoryManager.Instance.BagItem.Count; i++)
        {
            if (bagSlots[i] != null)
                bagSlots[i].RefreshGrid(InventoryManager.Instance.BagItem[i]);
        }
        for (int i = 0; i < quickSlots.Length && i < InventoryManager.Instance.SlotItem.Count; i++)
        {
            if (quickSlots[i] != null)
                quickSlots[i].RefreshGrid(InventoryManager.Instance.SlotItem[i]);
        }

    }
}
