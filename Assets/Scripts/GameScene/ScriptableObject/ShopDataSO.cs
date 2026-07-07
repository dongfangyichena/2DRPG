using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 商店的资产文件
/// </summary>
[CreateAssetMenu(menuName = "Data/Shop")]
public class ShopDataSO : ScriptableObject
{
    public string ShopName;
    public string Text;
   public ShopItemEntry[] Items;//商品列表
}
