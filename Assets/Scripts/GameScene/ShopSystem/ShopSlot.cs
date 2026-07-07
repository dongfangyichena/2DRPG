using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
/// <summary>
/// 单个商品组件
/// </summary>
public class ShopSlot : MonoBehaviour
{
    public Image icon;
    public TextMeshProUGUI price;
    public TMP_InputField input;
    public Button btnBuy;

    private ShopItemEntry entry;//商品列表数据结构
    private ShopPanel parentPanel;//夫面板
    /// <summary>
    /// 初始化格子
    /// </summary>
    /// <param name="itemEntry"></param>
    /// <param name="panel"></param>
    public void Init(ShopItemEntry itemEntry,ShopPanel panel)
    {
        entry = itemEntry;
        parentPanel=panel;
        ItemSO so = InventoryManager.Instance.GetItemSO(entry.itemID);
        if (so != null && icon != null)
        {
            icon.sprite=so.icon;
        }
        price.text = $"{entry.price} $";
        btnBuy.onClick.RemoveAllListeners();
        btnBuy.onClick.AddListener(OnBuy);

    }
    /// <summary>
    /// 购买函数
    /// </summary>
    private void OnBuy()
    {
        if (!int.TryParse(input.text, out int amount) || amount <= 0)
            amount = 1;

        int totalPrice = entry.price * amount;
        if (InventoryManager.Instance.gold < totalPrice)//金币不足时候弹出提示面板
        {
            UIManager.Instance.ShowPanel<TipPanel>().ChangeInfo("金币不足！");
            return;
        }
        InventoryManager.Instance.gold -= totalPrice;//扣钱
        InventoryManager.Instance.AddItem(entry.itemID, amount);//物品加到背包
        parentPanel.RefreshGold();

    }
}
