using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 单个任务的数据模板
/// </summary>
[CreateAssetMenu(menuName = "Quest/QuestData")]
public class QuestDataSO : ScriptableObject
{
    public string questID;
    public string questName;
    [TextArea] public string description; // 任务描述
    public E_QuestType questType;     // 类型
    //完成的条件
    public string targetID;         // 目标 ID（怪物名 / 物品 ID）
    public int targetCount;         // 需要数量
    //完成的奖励
    public int goldReward;          // 金币
    public RewardItem[] itemRewards; // 物品奖励
}
