using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// 对话导入工具 — 右键 DialogueDataSO → "从 CSV 导入对话"
/// CSV 格式：id,speakerName,text,nextID,choiceNextIDs,choiceTexts,endAction
/// 多值用 | 分隔，如 choiceNextIDs 列：3|4
/// </summary>
public class DialogueImporter
{
    //右键选择物品创建时候进行校验，判断是否是SO文件
    [MenuItem("Assets/从 CSV 导入对话", true)]
    private static bool ValidateImport()
    {
        return Selection.activeObject is DialogueDataSO;
    }

    [MenuItem("Assets/从 CSV 导入对话")]
    private static void ImportFromCSV()
    {
        DialogueDataSO data = Selection.activeObject as DialogueDataSO;
        if (data == null) 
            return;

        // 弹窗选 CSV 文件
        string csvPath = EditorUtility.OpenFilePanel("选择 CSV 对话文件", Application.dataPath, "csv");
        if (string.IsNullOrEmpty(csvPath)) return;

        string[] lines = File.ReadAllLines(csvPath);
        if (lines.Length < 2)
        {
            Debug.LogWarning("CSV 文件为空或只有表头！");
            return;
        }

        // 第一行是表头，跳过
        data.entries = new DialogueEntry[lines.Length - 1];

        for (int i = 1; i < lines.Length; i++)
        {
            string[] cols = lines[i].Split(',');

            DialogueEntry entry = new DialogueEntry();
            entry.id = int.Parse(cols[0]);
            entry.speakerName = cols[1];
            entry.text = cols[2];
            entry.nextID = int.Parse(cols[3]);

            // 解析选项 ID（用 | 分隔多个）
            if (!string.IsNullOrEmpty(cols[4]))
            {
                string[] ids = cols[4].Split('|');
                entry.choiceNextIDs = new int[ids.Length];
                for (int j = 0; j < ids.Length; j++)
                    entry.choiceNextIDs[j] = int.Parse(ids[j]);
            }
            else
            {
                entry.choiceNextIDs = new int[0];
            }

            // 解析选项文本
            if (!string.IsNullOrEmpty(cols[5]))
            {
                entry.choiceTexts = cols[5].Split('|');
            }
            else
            {
                entry.choiceTexts = new string[0];
            }

            // endAction
            entry.endAction = cols.Length > 6 ? cols[6] : "";

            data.entries[i - 1] = entry;
        }

        // 标脏，确保保存
        EditorUtility.SetDirty(data);
        AssetDatabase.SaveAssets();
        Debug.Log($"[对话导入] 成功！导入了 {data.entries.Length} 条对话到 {data.name}");
    }
}