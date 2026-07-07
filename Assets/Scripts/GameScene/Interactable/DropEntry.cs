using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 方便配置宝箱内的物品
/// </summary>
[Serializable]
public class DropEntry
{
    public string itemID;   // 对应 ItemSO.ItemID
    public int count = 1;   // 掉落数量
}
