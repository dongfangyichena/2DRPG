using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GamePanel : BasePanel
{
    public Image HealthBar;
    public Image HealthBlood;
    public Image EnegyBar;
    public BagSlot[] quickSlots;
    public Button btnSetting;
    public override void Init()
    {
        btnSetting.onClick.AddListener(()=>
        {
            UIManager.Instance.ShowPanel<SettingPanel>();
        });
    }
    //更新血条
    public void UpdateHealthBlood(float currentHP, float maxHP)
    {
        if (HealthBar != null && HealthBlood != null)
        {
            HealthBlood.fillAmount=currentHP/maxHP;
        }
    }
    //延迟更新血条
    public void UpdateHealthBar()
    {
        if (HealthBar.fillAmount > HealthBlood.fillAmount)
        {
            HealthBar.fillAmount-=Time.deltaTime;
        }
    }

    //更新能量条
    public void UpdateEnergyBar(float currentEnergy, float maxEnergy)
    {
        if (EnegyBar != null)
        {
            EnegyBar.fillAmount=currentEnergy/maxEnergy;
        }
    }
    /// <summary>
    /// 刷新快捷栏
    /// </summary>
    public void Refresh()
    {
        InventoryManager mgr = InventoryManager.Instance;
        for (int i = 0; i < quickSlots.Length && i < mgr.SlotItem.Count; i++)
        {
            if (quickSlots[i] != null)
                quickSlots[i].RefreshGrid(mgr.SlotItem[i]);
        }
    }
    public override void ShowMe()
    {
        base.ShowMe();
        Refresh();
    }
}
