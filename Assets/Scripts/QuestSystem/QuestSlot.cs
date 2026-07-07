using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// 任务列表的单个组件
/// </summary>
public class QuestSlot : MonoBehaviour
{
    public TextMeshProUGUI txtName;       // 任务名称
    public TextMeshProUGUI txtStatus;     // 状态文字
    public Button btn;          // 点击选中

    private string questID;
    private UnityAction<string> onClick;  //回调函数传给 QuestPanel
    public string QuestID => questID;

    /// <summary>
    /// 初始化任务格子
    /// </summary>
    public void Init(string questID, UnityAction<string> onClickCallback)
    {
        this.questID = questID;
        this.onClick = onClickCallback;
        btn.onClick.AddListener(() =>
        {
            onClick?.Invoke(questID);
        });
    }
    /// <summary>
    /// 每次打开面板刷新数据的显示
    /// </summary>
    /// <param name="data"></param>
    public void Refresh(QuestDataSO data)
    {
        txtName.text = data.questName;
        QuestProgress progress = QuestManager.Instance.GetProgress(questID);

        if (progress == null)
        {
            txtStatus.text = "[接取]";
            txtStatus.color = Color.white;
        }
        else if (progress.isClaimed)
        {
            txtStatus.text = "[已完成]";
            txtStatus.color = Color.gray;
        }
        else if (progress.isCompleted)
        {
            txtStatus.text = "[领取]";
            txtStatus.color = Color.green;
        }
        else
        {
            txtStatus.text = $"{progress.currentProgress}/{data.targetCount}";//进度
            txtStatus.color = Color.yellow;
        }
    }
}
