using System.Collections;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using UnityEngine;

public class BoarChaseState : BaseState
{
    public override void OnEnter(Enemy enemy)
    {
        currentEnemy = enemy;
        currentEnemy.currentSpeed=currentEnemy.data.chaseSpeed;
        currentEnemy.animator.SetBool("Run", true);
    }

    public override void OnLogicUpdate()
    {
        if (currentEnemy.lostTimeCounter <= 0)
            currentEnemy.SwitchState(E_NPCState.PatrolState);

        if (!currentEnemy.physicsCheck.isGround || (currentEnemy.physicsCheck.isWallLeft && currentEnemy.faceDir.x < 0) || (currentEnemy.physicsCheck.isWallRight && currentEnemy.faceDir.x > 0))
        {
            currentEnemy.sr.flipX = !currentEnemy.sr.flipX;
        }
    }

    public override void PhysicsUpdate()
    {
        
    }
    public override void OnExit()
    {
        currentEnemy.lostTimeCounter = currentEnemy.lostTime;
        currentEnemy.animator.SetBool("Run", false);
    }
}
