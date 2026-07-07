using UnityEngine;

public class QuestNPC : MonoBehaviour, IInteractable
{
    public string[] questChain;                       // 任务链
    public DialogueDataSO[] acceptDialogues;           // 对应每个任务的接取对话
    public DialogueDataSO[] progressDialogues;
    public DialogueDataSO[] completeDialogues;
    public DialogueDataSO finalDialogue;               // 链全部完成后的对话

    // 单人模式（热更用）
    public string questID;
    public DialogueDataSO acceptDialogue;
    public DialogueDataSO progressDialogue;
    public DialogueDataSO completeDialogue;
    public DialogueDataSO claimedDialogue;

    public void TriggerAction()
    {
        if (!string.IsNullOrEmpty(questID))
        {
            TriggerSingleQuest();
            return;
        }
        QuestManager mgr = QuestManager.Instance;

        // 算出当前是链上第几个任务
        string currentQuestID = null;
        int index = 0;

        for (int i = 0; i < questChain.Length; i++)
        {
            QuestProgress p = mgr.GetProgress(questChain[i]);
            if (p == null)
            {
                // 还没接 → 这就是当前任务
                currentQuestID = questChain[i];
                index = i;
                break;
            }
            else if (!p.isClaimed)
            {
                // 接了但没领 → 这也是当前任务
                currentQuestID = questChain[i];
                index = i;
                break;
            }
            // isClaimed → 这条做完了，继续往后找
        }

        // 全部完成了
        if (currentQuestID == null)
        {
            PlayDialogue(finalDialogue);
            return;
        }

        QuestProgress progress = mgr.GetProgress(currentQuestID);

        if (progress == null)
        {
            // 接取
            mgr.AcceptRequest(currentQuestID);
            PlayDialogue(acceptDialogues.Length > index ? acceptDialogues[index] : null);
        }
        else if (progress.isCompleted)
        {
            // 交付 + 领奖
            mgr.DeliverQuest(currentQuestID);
            PlayDialogue(completeDialogues.Length > index ? completeDialogues[index] : null);
        }
        else
        {
            // 进行中
            PlayDialogue(progressDialogues.Length > index ? progressDialogues[index] : null);
        }
    }
    void TriggerSingleQuest()
    {
        QuestManager mgr = QuestManager.Instance;
        QuestProgress progress = mgr.GetProgress(questID);

        if (progress == null)
        {
            mgr.AcceptRequest(questID);
            PlayDialogue(acceptDialogue);
        }
        else if (progress.isClaimed)
        {
            PlayDialogue(claimedDialogue);
        }
        else if (progress.isCompleted)
        {
            mgr.DeliverQuest(questID);
            PlayDialogue(completeDialogue);
        }
        else
        {
            PlayDialogue(progressDialogue);
        }
    }

    void PlayDialogue(DialogueDataSO data)
    {
        if (data == null) 
            return;
        UIManager.Instance.ShowPanel<DialoguePanel>().StartDialogue(data);
    }
}