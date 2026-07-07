using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCharacter : BaseCharacter
{
    public override void Awake()
    {
        base.Awake();
        if (FindObjectsByType<PlayerInputController>(FindObjectsSortMode.None).Length > 1)
        {
            Destroy(gameObject);
            return;
        }
        DontDestroyOnLoad(gameObject);
    }
    protected override void Update()
    {
        base.Update();
        UIManager.Instance.GetPanel<GamePanel>().UpdateHealthBlood(currentHP,data.maxHP);
        UIManager.Instance.GetPanel<GamePanel>().UpdateHealthBar();


    }

    public override void OnDamage(Attack attack)
    {
        EventCenter.Instance.EventTrigger(E_EventType.PlayerHurt,attack.transform);
    }
    //÷ÿ–¥À¿Õˆ∑Ω∑®
    public override void Die()
    {
        EventCenter.Instance.EventTrigger(E_EventType.PlayerDie);
    }

}
