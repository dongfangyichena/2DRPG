using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 单条对话的数据
/// </summary>
[Serializable]
public class DialogueEntry
{
    public int id;
    public string speakerName;
    public string text;
    public int nextID;//下一条对话的ID
    public int[] choiceNextIDs;//选项跳转的ID
    public string[] choiceTexts;//选项的文本
    public string endAction;//对话结束的后续行为
}
