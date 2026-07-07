using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// ���������   ����Ľ�ȡ�����ȼ�⣬��ɣ���������
/// </summary>
public class QuestManager : BaseManager<QuestManager>
{
    //�����б�
    public List<QuestDataSO> allQuests;
    //���ڽ����е�����
    public Dictionary<string, QuestProgress> progresses = new Dictionary<string, QuestProgress>();
    //NPC��ȡ����
    public List<string> discoveredIDs = new List<string>();
    private QuestManager() 
    {
        //����
        allQuests = new List<QuestDataSO>(Resources.LoadAll<QuestDataSO>("Quests"));
    }

    /// <summary>
    /// ��ȡ����
    /// </summary>
    /// <param name="requestID">����������ID</param>
    public void AcceptRequest(string requestID)
    {
        //����Ѿ���ȡ�����������У������ٴν�ȡ��
        if (progresses.ContainsKey(requestID)) 
            return;
        QuestDataSO questData = allQuests.Find(q=>q.questID==requestID);
        if(questData==null)
            return;
        //�����ʼ��
        progresses[requestID] = new QuestProgress
        {
            questID = requestID,
            currentProgress = 0,
            isCompleted = false,
            isClaimed = false
        };
        if (!discoveredIDs.Contains(requestID))
            discoveredIDs.Add(requestID);
        if (questData.questType == E_QuestType.Talk)
            {
                 progresses[requestID].isCompleted = true;
            }
    }
    /// <summary>
    /// ���½���
    /// </summary>
    /// <param name="targetID">������Ҫ��ɵ�Ŀ����Ʒ���߹���</param>
    /// <param name="count">����������ɱ��һֻ�ֻ��߼���һ�仨�͸���</param>
    public void UpdateProgress(string targetID, int count = 1)
    {
        foreach (var kv in progresses)
        {
            var progress= kv.Value;
            //�Ѿ���ɵ�
            if(progress.isCompleted)
                continue;
            QuestDataSO questData = allQuests.Find(q => q.questID == progress.questID);
            if (questData == null || questData.targetID != targetID)
            {
                continue;
            }
            progress.currentProgress = Mathf.Min(progress.currentProgress+count,questData.targetCount);
            if (progress.currentProgress >= questData.targetCount)
            {
                progress.isCompleted = true;
            }

        }
    }
    /// <summary>
    /// ��ȡ����
    /// </summary>
    /// <param name="requestID">����ID</param>
    public void ClaimReward(string requestID)
    {
        if (!progresses.TryGetValue(requestID, out QuestProgress prog)|| !prog.isCompleted || prog.isClaimed) 
            return;
        QuestDataSO questData = allQuests.Find(q => q.questID == requestID);
        if (questData == null)
            return;
        InventoryManager.Instance.gold += questData.goldReward;
        foreach (var item in questData.itemRewards)
        {
            InventoryManager.Instance.AddItem(item.itemID, item.count);
        }
        prog.isClaimed = true;
    }
    /// <summary>
    /// ��ѯ�������
    /// </summary>
    /// <param name="questID"></param>
    /// <returns></returns>
    public QuestProgress GetProgress(string questID)
    {
        progresses.TryGetValue(questID, out QuestProgress p);
        return p;
    }
    // ����ϵͳ�Ƚ������ý���
    public void DeliverQuest(string questID)
    {
        QuestDataSO data = allQuests.Find(q => q.questID == questID);
        if (data == null) return;
        // ����Ʒ
        InventoryManager.Instance.RemoveItem(data.targetID, data.targetCount);
        // �콱��
        ClaimReward(questID);
    }
    //����
    public void SaveData(SaveData data)
    {
        data.discoveredQuestIDs = new List<string>(discoveredIDs);
        data.questProgresses = new List<QuestProgress>(progresses.Values);
    }
    //��ȡ
    public void LoadFromData(SaveData data)
    {
        if (data.discoveredQuestIDs != null)
            discoveredIDs = data.discoveredQuestIDs;

        progresses.Clear();
        if (data.questProgresses != null)
            foreach (var p in data.questProgresses)
                progresses[p.questID] = p;
    }
}
