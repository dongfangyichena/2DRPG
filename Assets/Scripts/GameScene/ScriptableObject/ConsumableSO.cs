using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 消耗品的数据配置
/// </summary>
[CreateAssetMenu(menuName = "Data/ConsumableItem")]

public class ConsumableSO : ItemSO
{
    public int HP;//血量
    public int Energy;//能量
    //提供给外部调用的方法
    public void Use(BaseCharacter targerCharacter)
    {
        targerCharacter.currentHP = Mathf.Min(targerCharacter.currentHP+HP,targerCharacter.data.maxHP);
    }
}
