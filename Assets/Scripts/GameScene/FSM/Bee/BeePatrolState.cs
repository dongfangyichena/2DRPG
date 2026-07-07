using System.Collections;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using UnityEngine;

public class BeePatrolState : BaseState
{
    private Vector3 target;
    private Vector3 moveDir;

    public override void OnEnter(Enemy enemy)
    {
        currentEnemy = enemy;
        currentEnemy.currentSpeed = currentEnemy.data.normalSpeed;
        target = enemy.GetNewPoint();
    }

    public override void OnLogicUpdate()
    {
        if (currentEnemy.FoundPlayer())
            currentEnemy.SwitchState(E_NPCState.ChaseState);

        if (Mathf.Abs(target.x - currentEnemy.transform.position.x) < 0.1f && Mathf.Abs(target.y - currentEnemy.transform.position.y) < 0.1f)
        {
            currentEnemy.isWait = true;
            target = currentEnemy.GetNewPoint();
        }
        moveDir = (target - currentEnemy.transform.position).normalized;
        currentEnemy.sr.flipX = moveDir.x > 0;
    }

    public override void PhysicsUpdate()
    {
        if (!currentEnemy.isWait && !currentEnemy.isHurt && !currentEnemy.isDead)
        {
            currentEnemy.rb.velocity = moveDir * currentEnemy.currentSpeed * Time.deltaTime;
        }
        else
        {
            currentEnemy.rb.velocity = Vector2.zero;
        }
    }
    public override void OnExit()
    {
       
    }
}
