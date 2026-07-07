using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 一个数据结构类，用于存储存档数据的。
/// </summary>
public class SaveData
{
    public int CheckPointID;
    public string SceneName;
    public float posX, posY, posZ;
    public bool playerFlipX;
    public float currentHP;
    public float currentEnergy;
    public int gold;//未来的角色现有的金币
    public List<ItemData>items;
    public List<ItemData> quickItems;
    public List<int> openedChestIDs;    // 已开宝箱 ID
    public List<int> killedEnemyIDs;    // 已死怪物 ID
    public List<int> activatedCheckpoints; // 已激活存档点
    public List<string> discoveredQuestIDs;           // 已发现的任务
    public List<QuestProgress> questProgresses;        // 进行中的任务进度
}

