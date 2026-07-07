using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopPanel : BasePanel
{
    public TextMeshProUGUI gold;
    public Button btnQuit;
    public ShopSlot[] slots;

    private ShopDataSO currentShop;
    public override void Init()
    {
        btnQuit.onClick.AddListener(()=>
        {
            UIManager.Instance.HidePanel<ShopPanel>();
        });
    }
    public void OpenShop(ShopDataSO shop)
    {
        currentShop = shop;
        RefreshGold();
        for (int i = 0; i < slots.Length; i++)
        {
            if (i < shop.Items.Length && shop.Items[i] != null)
            {
                slots[i].gameObject.SetActive(true);
                slots[i].Init(shop.Items[i], this);
            }
            else
            {
                slots[i].gameObject.SetActive(false);
            }
        }

    }
    //Ë¢ÐÂ½ð±Ò
    public void RefreshGold()
    {
        gold.text = $" {InventoryManager.Instance.gold}";
    }
}
    
