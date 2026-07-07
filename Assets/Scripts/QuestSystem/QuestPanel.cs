using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 任务面板，左边为任务列表，右边为人物的详情
/// </summary>
public class QuestPanel : BasePanel
{
    public Transform slotContainer;// ScrollView Conten预制体的父物体
    public GameObject questSlot;// QuestSlot 预制体

    public TextMeshProUGUI requestName;
    public TextMeshProUGUI requestDescription;
    public TextMeshProUGUI requestProgress;
    public Transform rewardContainer;//reward预制体的父物体
    public GameObject rewardSlotPrefab;// RewardSlot 预制体
    public Button btnAction;// 接取/领取
    public TextMeshProUGUI txtBtnLabel;// 按钮上的文字

    public Button btnClose;

    private string currentQuestID;
    private QuestDataSO currentData;

    public Sprite goldIcon;

    private List<QuestSlot> slotList = new List<QuestSlot>();
    public override void Init()
    {
        btnClose.onClick.AddListener(()=>
        {
            UIManager.Instance.HidePanel<QuestPanel>();
        });
        btnAction.onClick.AddListener(OnActionClick);
        
    }
    public override void ShowMe()
    {
        base.ShowMe();
        Time.timeScale = 0;
        RefreshAll();
    }

    public override void HideMe(UnityEngine.Events.UnityAction callback)
    {
        base.HideMe(callback);
        Time.timeScale = 1;
    }

    /// <summary>
    /// 刷新和生成格子
    /// </summary>
    public void RefreshAll()
    {
        //清除旧的
        foreach (var slot in slotList)
        {
            Destroy(slot.gameObject);
        }
        slotList.Clear();
        //生成新的
        foreach (var questID in QuestManager.Instance.discoveredIDs)
        {
            var quest = QuestManager.Instance.allQuests.Find(q => q.questID == questID);
            var requestSlot = Instantiate(questSlot, slotContainer);
            var slot=requestSlot.GetComponent<QuestSlot>();
            if(slot==null)
                continue;
            slot.Init(quest.questID, OnSlotClick);
            slot.Refresh(quest);
            slotList.Add(slot);
        }
        //把右侧显示的删了
        ClearDetail();
    }
    /// <summary>
    /// 点击左侧任务按钮
    /// </summary>
    public void OnSlotClick(string questID)
    {
        currentQuestID = questID;
        currentData=QuestManager.Instance.allQuests.Find(q => q.questID == questID);
        if (currentData==null)
        {
            return;
        }
        //显示详情信息
        ShowDetails(currentData);
    }
    /// <summary>
    /// 显示右侧的详细信息
    /// </summary>
    /// <param name="dat">任务的SO配置数据</param>
    public void ShowDetails(QuestDataSO data)
    {
        requestName.text = data.questName;
        requestDescription.text = data.description;
        QuestProgress progress = QuestManager.Instance.GetProgress(data.questID);
        if (progress != null)
        {
            requestProgress.text = $"当前任务进度: {progress.currentProgress}/{data.targetCount}";
        }
        else
        {
            requestProgress.text = $"当前任务进度: 0/{data.targetCount}";

        }
        //清除旧的
        foreach (Transform child in rewardContainer)
            Destroy(child.gameObject);
        //生成新的
        //金币
        if (data.goldReward > 0)
        {
            var goldSlot = Instantiate(rewardSlotPrefab, rewardContainer).GetComponent<RewardSlot>();
            goldSlot.SetReward(goldIcon, data.goldReward); // 金币图标后面拖
            
        }
        //物品
        foreach (var reward in data.itemRewards)
        {
            var slot = Instantiate(rewardSlotPrefab, rewardContainer).GetComponent<RewardSlot>();
            ItemSO itemSO = InventoryManager.Instance.GetItemSO(reward.itemID);
            if (itemSO != null)
                slot.SetReward(itemSO.icon, reward.count);
        }
        //刷新接受完成的按钮
        RefreshButton();
    }
    /// <summary>
    /// 刷新接受任务领取奖励的按钮
    /// </summary>
    public void RefreshButton()
    {
        QuestProgress progress = QuestManager.Instance.GetProgress(currentQuestID);
        if (progress==null)
        {

            txtBtnLabel.text = "接取任务";
            btnAction.interactable = true;
        }
        else if (progress.isClaimed)
        {
            txtBtnLabel.text = "已完成";
            btnAction.interactable = false;
        }
        else if (progress.isCompleted)
        {
            if (currentData.questType == E_QuestType.Deliver)
            {
                txtBtnLabel.text = "找NPC交付";
                btnAction.interactable = false;
            }
            else
            {
                txtBtnLabel.text = "领取奖励";
                btnAction.interactable = true;
            }
        }
        else
        {
            txtBtnLabel.text = $"当前任务进度: {progress.currentProgress}/{currentData.targetCount}";
            btnAction.interactable = false;
        }

    }
    /// <summary>
    /// 点击接取/完成按钮触发
    /// </summary>
    public void OnActionClick()
    {
        QuestProgress progress = QuestManager.Instance.GetProgress(currentQuestID);
        if (progress == null)
            QuestManager.Instance.AcceptRequest(currentQuestID);
        else if (progress.isCompleted && !progress.isClaimed)
            QuestManager.Instance.ClaimReward(currentQuestID);
        RefreshButton();
        //刷新任务列表
        RefreshSlotList();
        if (currentData != null)
        {
            progress = QuestManager.Instance.GetProgress(currentQuestID);
            requestProgress.text = progress != null
                ? $"当前任务进度: {progress.currentProgress}/{currentData.targetCount}"
                : $"当前任务进度: 0/{currentData.targetCount}";
        }
    }

    void RefreshSlotList()
    {
        foreach (var slot in slotList)
        {
            var data = QuestManager.Instance.allQuests.Find(q => q.questID == slot.QuestID);
            if (data != null) 
                slot.Refresh(data);
        }
    }
    /// <summary>
    /// 清理右侧的
    /// </summary>
    void ClearDetail()
    {
        requestName.text = "";
        requestDescription.text = "";
        requestProgress.text = "";
        txtBtnLabel.text = "请选择任务";
        btnAction.interactable = false;
        foreach (Transform child in rewardContainer)
            Destroy(child.gameObject);
    }
}
