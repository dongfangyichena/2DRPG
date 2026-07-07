using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ноеё
/// </summary>
public class Snail : Enemy
{
    public override void Awake()
    {
        base.Awake();
        patrolState = new SnailPatrolState();
        skillState = new SnailSkillState();
    }
    public override void Move()
    {
        if (!animator.GetCurrentAnimatorStateInfo(0).IsName("preMove")&&!animator.GetCurrentAnimatorStateInfo(0).IsName("HideRecover"))
            base.Move();
    }
}
