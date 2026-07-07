using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum E_EventType
{
    PlayerHurt,//注册玩家受伤事件
    PlayerDie,//注册玩家死亡事件
    EnemyHurt,//注册怪物受伤事件
    EnemyDie,//注册怪物死亡事件
    DialogueEndOpenShop,//对话结束打开商店的事件
}
