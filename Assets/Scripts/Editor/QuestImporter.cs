using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// 任务导入工具 — 右键 Assets → "从 CSV 导入任务"
/// CSV 格式：questID,questName,description,questType,targetID,targetCount,goldReward,itemRewards
/// itemRewards 格式：itemID:count|itemID:count（多项用 | 分隔）
/// </summary>
public class QuestImporter
{
    [MenuItem("Assets/从 CSV 导入任务")]
    private static void ImportFromCSV()
    {
        // 弹窗选 CSV 文件
        string csvPath = EditorUtility.OpenFilePanel("选择任务 CSV 文件", Application.dataPath, "csv");
        if (string.IsNullOrEmpty(csvPath)) return;

        string[] lines = File.ReadAllLines(csvPath);
        if (lines.Length < 2)
        {
            Debug.LogWarning("CSV 文件为空或只有表头！");
            return;
        }

        // 选择保存文件夹
        string saveFolder = EditorUtility.OpenFolderPanel("选择保存文件夹（必须在 Resources 下）", "Assets/Resources/Quests", "");
        if (string.IsNullOrEmpty(saveFolder)) return;

        // 转成相对路径
        if (!saveFolder.StartsWith(Application.dataPath))
        {
            Debug.LogError("请选择 Assets 目录下的文件夹！");
            return;
        }
        string relativePath = "Assets" + saveFolder.Substring(Application.dataPath.Length);

        int count = 0;

        // 跳过表头（第一行）
        for (int i = 1; i < lines.Length; i++)
        {
            string[] cols = lines[i].Split(',');

            if (cols.Length < 7) continue;

            QuestDataSO data = ScriptableObject.CreateInstance<QuestDataSO>();
            data.questID = cols[0];
            data.questName = cols[1];
            data.description = cols[2];

            // 解析枚举
            switch (cols[3])
            {
                case "Kill": data.questType = E_QuestType.Kill; break;
                case "Collect": data.questType = E_QuestType.Collect; break;
                case "Deliver": data.questType = E_QuestType.Deliver; break;
                default:
                    Debug.LogWarning($"第{i + 1}行 questType 无效: {cols[3]}");
                    continue;
            }

            data.targetID = cols[4];
            data.targetCount = int.Parse(cols[5]);
            data.goldReward = int.Parse(cols[6]);

            // 解析物品奖励
            if (cols.Length > 7 && !string.IsNullOrEmpty(cols[7]))
            {
                string[] items = cols[7].Split('|');
                data.itemRewards = new RewardItem[items.Length];
                for (int j = 0; j < items.Length; j++)
                {
                    string[] parts = items[j].Split(':');
                    data.itemRewards[j] = new RewardItem
                    {
                        itemID = parts[0],
                        count = int.Parse(parts[1])
                    };
                }
            }
            else
            {
                data.itemRewards = new RewardItem[0];
            }

            // 保存为 asset
            string assetPath = $"{relativePath}/{data.questID}.asset";
            AssetDatabase.CreateAsset(data, assetPath);
            count++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"[任务导入] 成功！导入了 {count} 个任务到 {relativePath}");
    }
}