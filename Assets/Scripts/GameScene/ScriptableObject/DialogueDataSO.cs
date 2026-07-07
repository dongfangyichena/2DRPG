using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 对话数据资产
/// </summary>
[CreateAssetMenu(menuName = "Data/Dialogue")]
public class DialogueDataSO : ScriptableObject
{
    public int entryID = 1;
    public DialogueEntry[] entries;
    /// <summary>
    /// 同过ID获取对话
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public DialogueEntry GetEntry(int id)
    {
        foreach (var e in entries)
        {
            if (e.id == id) 
                return e;
        }
        return null;
    }
}
