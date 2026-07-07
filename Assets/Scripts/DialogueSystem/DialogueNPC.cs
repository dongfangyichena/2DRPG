 using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 按E触发对话类似商店NPC
/// </summary>
public class DialogueNPC : MonoBehaviour, IInteractable
{
    public DialogueDataSO dialogueData;
    public ShopDataSO shopData;
    public void TriggerAction()
    {
       if(dialogueData==null)
            return;
        //显示对话面板开始初始化
     DialoguePanel panel=UIManager.Instance.ShowPanel<DialoguePanel>();
        panel.StartDialogue(dialogueData);

    }
    private void OnEnable()
    {
        // 监听对话结束 打开商店事件
        EventCenter.Instance.AddEventListener(E_EventType.DialogueEndOpenShop, OpenShop);
    }

    private void OnDisable()
    {
        EventCenter.Instance.RemoveEventListener(E_EventType.DialogueEndOpenShop,OpenShop);
    }

    private void OpenShop()
    {
        if (shopData != null)
        {
            ShopPanel panel = UIManager.Instance.ShowPanel<ShopPanel>();
            panel.OpenShop(shopData);
        }
    }
}
