using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 攻击相关的脚本
/// </summary>
public class Attack : MonoBehaviour
{
    public int damage;
    public float attackRange;
    public float attackRate;


    private void OnTriggerStay2D(Collider2D collision)
    {
       collision.GetComponent<BaseCharacter>()?.Damage(this);

    }
}
