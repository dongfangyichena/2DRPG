using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boar : Enemy
{
    public override void Awake()
    {
        base.Awake();
        patrolState=new BoarPatrolState();
        chaseState = new BoarChaseState();
    }
    public override void OnDie()
    {
        base.OnDie();
        QuestManager.Instance.UpdateProgress(enemyID);
    }

}
