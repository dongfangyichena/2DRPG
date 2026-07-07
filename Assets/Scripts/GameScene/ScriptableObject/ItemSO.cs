using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 物品的数据配置
/// </summary>
public enum ItemType
{
    Consumable,//消耗品
    Equipment,//装备
    QuestItem,//人物道具
}
[CreateAssetMenu(menuName = "Data/Item")]
public class ItemSO : ScriptableObject
{
    public string ItemID;
    public string ItemName;
    public Sprite icon;
    public ItemType itemType;
    public string Description;
    public int maxStack = 99;
}
