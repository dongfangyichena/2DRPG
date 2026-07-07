using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 任务进度的数据结构类
/// </summary>
[System.Serializable]
public class QuestProgress
{
    public string questID;
    public int currentProgress;   // 当前进度
    public bool isCompleted;   // 条件达标
    public bool isClaimed;     // 奖励已领
}
