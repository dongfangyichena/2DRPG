local cfg = {
    npcName = "春节使者",
    npcPos = { x = -6.19, y = 1.09 },
    dialogue = {
        accept  = "春节快乐！",
        progress = "还差几个红包，加油！",
        complete = "这是你的新年红包！新年快乐！",
        claimed  = "祝你新的一年冒险顺利！"
    },
    quest = {
        id = "Spring2024",
        name = "春节红包",
        description = "和春节使者对话领取新年大礼！",
        type = "Talk",
        targetID = "",
        targetCount = 0,
        goldReward = 5000,
        itemRewards = "health_potion:10"
    }
}

function OnLoad()
    CS.HotfixBridge.RegisterQuest(
        cfg.quest.id, cfg.quest.name, cfg.quest.description,
        cfg.quest.type, cfg.quest.targetID, cfg.quest.targetCount,
        cfg.quest.goldReward, cfg.quest.itemRewards
    )
    CS.HotfixBridge.SpawnQuestNPC(
        cfg.npcName,
        cfg.npcPos.x, cfg.npcPos.y,
        cfg.quest.id,
        cfg.dialogue.accept,
        cfg.dialogue.progress,
        cfg.dialogue.complete,
        cfg.dialogue.claimed
    )
    print("[Lua] 春节活动 NPC 已生成")
end