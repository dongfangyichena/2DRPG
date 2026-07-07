using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoarPatrolState : BaseState
{
    public override void OnEnter(Enemy enemy)
    {
        currentEnemy = enemy;
        currentEnemy.currentSpeed = currentEnemy.data.normalSpeed;

    }
    public override void OnLogicUpdate()
    {
        if (currentEnemy.FoundPlayer())
        {
            currentEnemy.SwitchState(E_NPCState.ChaseState);
        }
        if (!currentEnemy.physicsCheck.isGround || (currentEnemy.physicsCheck.isWallLeft && currentEnemy.faceDir.x < 0 )|| (currentEnemy.physicsCheck.isWallRight && currentEnemy.faceDir.x > 0))
        {
            currentEnemy.isWait = true;
            currentEnemy.animator.SetBool("Walk", false);
        }
        else
        {
            currentEnemy.animator.SetBool("Walk", true);
        }
    }
    public override void PhysicsUpdate()
    {
       
    }
    public override void OnExit()
    {
        currentEnemy.animator.SetBool("Walk", false);
    }

    

  
}
