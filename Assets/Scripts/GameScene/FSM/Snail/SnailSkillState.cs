using System.Collections;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class SnailSkillState : BaseState
{
    public override void OnEnter(Enemy enemy)
    {
       currentEnemy = enemy;
       currentEnemy.currentSpeed=enemy.data.chaseSpeed;
        currentEnemy.animator.SetBool("Run",false);
        currentEnemy.animator.SetBool("Hide",true);
        currentEnemy.animator.SetTrigger("Skill");
        currentEnemy.lostTimeCounter = currentEnemy.lostTime;
        currentEnemy.GetComponent<EnemyCharacter>().invulnerable = true;
        currentEnemy.GetComponent<EnemyCharacter>().invulnerableTime = currentEnemy.lostTimeCounter;

    }
    public override void OnLogicUpdate()
    {
        if (currentEnemy.lostTimeCounter <= 0)
            currentEnemy.SwitchState(E_NPCState.PatrolState);
        currentEnemy.GetComponent<EnemyCharacter>().invulnerableTime = currentEnemy.lostTimeCounter;
    }
    public override void PhysicsUpdate()
    {

    }
    public override void OnExit()
    {
        currentEnemy.animator.SetBool("Hide", false);
    }

}
