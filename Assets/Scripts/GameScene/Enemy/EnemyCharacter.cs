using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyCharacter : BaseCharacter
{
    public override void OnDamage(Attack attack)
    {
        GetComponent<Enemy>().OnDamage(attack.transform);

    }

    public override void Die()
    {
        GetComponent<Enemy>().OnDie();
        EventCenter.Instance.EventTrigger(E_EventType.EnemyDie);
    }
}
