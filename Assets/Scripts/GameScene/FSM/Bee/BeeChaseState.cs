using System.Collections;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using UnityEngine;

public class BeeChaseState : BaseState
{
    private Attack attack;
    private Vector3 target;
    private Vector3 moveDir;
    private bool isAttack;
    private float attackRateCounter = 0;

    public override void OnEnter(Enemy enemy)
    {
        currentEnemy = enemy;
        currentEnemy.currentSpeed = currentEnemy.data.chaseSpeed;
        attack = enemy.GetComponent<Attack>();

        currentEnemy.lostTimeCounter = currentEnemy.lostTime;

        currentEnemy.animator.SetBool("chase", true);
    }
    public override void OnLogicUpdate()
    {
        if (currentEnemy.lostTimeCounter <= 0)
            currentEnemy.SwitchState(E_NPCState.PatrolState);

        target = new Vector3(currentEnemy.attacker.position.x, currentEnemy.attacker.position.y + 1.5f, 0);

        //ÅÐ¶Ï¹¥»÷¾àÀë
        if (Mathf.Abs(target.x - currentEnemy.transform.position.x) <= attack.attackRange && Mathf.Abs(target.y - currentEnemy.transform.position.y) <= attack.attackRange)
        {
            //¹¥»÷
            isAttack = true;
            if (!currentEnemy.isHurt)
                currentEnemy.rb.velocity = Vector2.zero;

            //¼ÆÊ±Æ÷
            attackRateCounter -= Time.deltaTime;
            if (attackRateCounter <= 0)
            {
                currentEnemy.animator.SetTrigger("attack");
                attackRateCounter = attack.attackRate;
            }
        }
        else    //³¬³ö¹¥»÷·¶Î§
        {
            isAttack = false;
        }

        moveDir = (target - currentEnemy.transform.position).normalized;
        currentEnemy.sr.flipX = moveDir.x > 0;
    }

    public override void PhysicsUpdate()
    {
        if (!currentEnemy.isHurt && !currentEnemy.isDead && !isAttack)
        {
            currentEnemy.rb.velocity = moveDir * currentEnemy.currentSpeed * Time.deltaTime;
        }
        currentEnemy.attackRoot.localScale = currentEnemy.sr.flipX
       ? new Vector3(-1, 1, 1)
       : Vector3.one;
    }
    public override void OnExit()
    {
        currentEnemy.animator.SetBool("chase", false);
    }

}
