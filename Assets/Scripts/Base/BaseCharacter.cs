using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public abstract class BaseCharacter : MonoBehaviour
{
    public CharacterDataSO data;
    public int currentHP;
    //层级
    public LayerMask targetLayer;
    private Rigidbody2D rb;
    //短暂时间内无敌
    public float invulnerableTime;
    public bool invulnerable;
    //事件来处理受伤的一系列逻辑

    public virtual void Awake()
    {
        currentHP = data.maxHP;
        rb = GetComponent<Rigidbody2D>();
    }
    protected virtual void Update()
    {
        if (invulnerable)
        {
            invulnerableTime -= Time.deltaTime;
            if (invulnerableTime <= 0)
            {
                invulnerable = false;
            }
        }
    }
    //攻击的方法
    public virtual void Damage(Attack attack)
    {
        if (currentHP <= 0) 
            return;
        if (invulnerable)
            return;
        if (currentHP - attack.damage > 0)
        {
            currentHP -= attack.damage;
            OnDamage(attack);//供子类重写的
            TriggerInvulnerable();
        }
        else
        {
            currentHP = 0;
            Die();
        }
    }
    //死亡的方法
    public abstract void Die();

    //无敌的方法
    public virtual void TriggerInvulnerable()
    {
        if (!invulnerable)
        {
            invulnerable = true;
            invulnerableTime = data.invincibleDuration;

        }
    }
    public virtual void OnDamage(Attack attack) { }
}
