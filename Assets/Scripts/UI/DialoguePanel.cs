using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
/// <summary>
/// 对话面板
/// </summary>
public class DialoguePanel : BasePanel
{
    public TextMeshProUGUI SpeakerName;
    public TextMeshProUGUI Text;
    public Button btnGoOn;
    public Button[] ChoiceBtns;
    public TextMeshProUGUI[] choiceTexts;
    private DialogueDataSO currentData;
    private DialogueEntry currentEntry;
    public bool isTyping;//是否正在打字
    private Coroutine typeCoroutine;//打字的协程


    public override void Init()
    {
        btnGoOn.onClick.AddListener(OnNextClick);
        for(int i=0;i<ChoiceBtns.Length;i++)
        {
            int index = i;//闭包
            ChoiceBtns[i].onClick.AddListener(() =>
            {
                OnChoiceClick(index);
            });

        }
       
    }
    /// <summary>
    /// 外部接口，开启对话,比如给NPC
    /// </summary>
    /// <param name="data"></param>
    public void StartDialogue(DialogueDataSO data)
    {
        currentData = data;
        //对话出现字的函数
        ShowEntry(currentData.GetEntry(currentData.entryID));
    }
    /// <summary>
    /// 显示指定ID的对话
    /// </summary>
    /// <param name="entry"></param>
    private void ShowEntry(DialogueEntry entry)
    {
        if (entry == null)//没有下一句了
        {
            CloseDialogue();
            return;
        }
        currentEntry = entry;
        SpeakerName.text=entry.speakerName;
        //打字机效果字体出来,用协程
        if(typeCoroutine!=null)
            StopCoroutine(typeCoroutine);//如果前面有未打完的字就停掉
        typeCoroutine = StartCoroutine(TypeText(entry.text));
        //显示按钮的逻辑
        //有选项，就不会有继续按钮，会从三个选项选，如果不需要你选的话才会有继续的选项
        bool hasChoices = entry.choiceNextIDs != null && entry.choiceNextIDs.Length > 0;//判断是否有选项下一步
        btnGoOn.gameObject.SetActive(!hasChoices);
        for (int i = 0; i < ChoiceBtns.Length; i++)
        {
            bool active = hasChoices && i < entry.choiceNextIDs.Length;
            ChoiceBtns[i].gameObject.SetActive(active);
            if (active) 
                choiceTexts[i].text = entry.choiceTexts[i];
        }


    }
    /// <summary>
    /// 每隔一会打出来一个字
    /// </summary>
    /// <param name="text"></param>
    /// <returns></returns>
    private IEnumerator TypeText(string text)
    {
        isTyping = true;
        Text.text = "";//先把之前的清空了
        foreach (char c in text)
        {
            Text.text += c;
            yield return new WaitForSeconds(0.03f);
        }
        isTyping=false;
    }
    /// <summary>
    /// 点击继续按钮的函数
    /// </summary>
    private void OnNextClick()
    {
        if (isTyping)  //如果正在打印就直接显示全文停止打印
        {
            StopCoroutine(typeCoroutine);
            Text.text=currentEntry.text;
            isTyping=false ;
            return;
        }
        if (currentEntry.nextID > 0)//打印完了点击直接跳转下一句了
        {
            ShowEntry(currentData.GetEntry(currentEntry.nextID));
        }
        else
        {
            // nextID = 0 或负数 ,对话到底了决定后续的行为
            HandleEndAction(currentEntry.endAction);
            CloseDialogue();
        }

    }
    /// <summary>
    /// 选项点击
    /// </summary>
    /// <param name="index"></param>
    private void OnChoiceClick(int index)
    {
        if(isTyping)
            return;
        if (index >= currentEntry.choiceNextIDs.Length) 
            return;
        int nextID = currentEntry.choiceNextIDs[index];
        if (nextID > 0)//有下一句
        {
            ShowEntry(currentData.GetEntry(nextID));
        }
        else
        {
            HandleEndAction(currentEntry.endAction);
            CloseDialogue();
        }
    }
    /// <summary>
    /// 对话结束
    /// </summary>
    private void CloseDialogue()
    {
        UIManager.Instance.HidePanel<DialoguePanel>();
    }
    /// <summary>
    /// 对话结束后要做什么，比如打开商店，接取任务，后续可拓展
    /// </summary>
    /// <param name="action">行为名</param>
    private void HandleEndAction(string action)
    {
        if (string.IsNullOrEmpty(action)) 
            return;  // 无行为，什么都不做
        if (action == "OpenShop")
        {
            EventCenter.Instance.EventTrigger(E_EventType.DialogueEndOpenShop);
        }
        //任务系统
    }

}
