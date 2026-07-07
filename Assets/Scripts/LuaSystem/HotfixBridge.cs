using UnityEngine;
using XLua;

/// <summary>
/// 热更桥给Lua调用c#接口
/// </summary>
[LuaCallCSharp]
public static class HotfixBridge
{
    private static GameObject npcPrefab;//预制体
    public static void Init(GameObject questNPCPrefab)
    {
        npcPrefab = questNPCPrefab;
    }
    /// <summary>Lua 调：动态注册任务到 QuestManager</summary>
    public static void RegisterQuest(string id, string name, string desc,
        string typeStr, string targetID, int targetCount, int gold, string itemRewardsStr)
    {
        QuestDataSO so = ScriptableObject.CreateInstance<QuestDataSO>();
        so.questID = id;
        so.questName = name;
        so.description = desc;

        switch (typeStr)
        {
            case "Kill": so.questType = E_QuestType.Kill; break;
            case "Collect": so.questType = E_QuestType.Collect; break;
            case "Deliver": so.questType = E_QuestType.Deliver; break;
            case "Talk": so.questType = E_QuestType.Talk; break;
        }

        so.targetID = targetID;
        so.targetCount = targetCount;
        so.goldReward = gold;

        // 解析 "health_potion:10|energy_potion:5"
        if (!string.IsNullOrEmpty(itemRewardsStr))
        {
            string[] items = itemRewardsStr.Split('|');
            so.itemRewards = new RewardItem[items.Length];
            for (int i = 0; i < items.Length; i++)
            {
                string[] parts = items[i].Split(':');
                so.itemRewards[i] = new RewardItem
                {
                    itemID = parts[0],
                    count = int.Parse(parts[1])
                };
            }
        }
        else
        {
            so.itemRewards = new RewardItem[0];
        }

        QuestManager.Instance.allQuests.Add(so);
        Debug.Log($"[HotfixBridge] 动态注册任务: {id}");
    }

    /// <summary>Lua 调：在场景里生成 QuestNPC</summary>
    public static void SpawnQuestNPC(string name, float x, float y, string questID,
        string acceptTxt, string progressTxt, string completeTxt, string claimedTxt)
    {
        if (npcPrefab == null)
        {
            Debug.LogError("[HotfixBridge] npcPrefab 未初始化！");
            return;
        }

        GameObject obj = Object.Instantiate(npcPrefab, new Vector3(x, y, 0), Quaternion.identity);
        obj.name = name;

        QuestNPC npc = obj.GetComponent<QuestNPC>();
        npc.questID = questID;
        npc.acceptDialogue = MakeDialogue(acceptTxt);
        npc.progressDialogue = MakeDialogue(progressTxt);
        npc.completeDialogue = MakeDialogue(completeTxt);
        npc.claimedDialogue = MakeDialogue(claimedTxt);

        Debug.Log($"[HotfixBridge] 动态生成 NPC: {name} at ({x}, {y})");
    }

    static DialogueDataSO MakeDialogue(string text)
    {
        DialogueDataSO so = ScriptableObject.CreateInstance<DialogueDataSO>();
        so.entries = new DialogueEntry[1];
        so.entries[0] = new DialogueEntry { id = 1, text = text, nextID = -1 };
        return so;
    }
}