using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ×´Ì¬»ú»ùÀà
/// </summary>
public abstract class BaseState
{
    protected Enemy currentEnemy;
    public abstract void OnEnter(Enemy enemy);
    public abstract void OnLogicUpdate();
    public abstract void PhysicsUpdate();
    public abstract void OnExit();

}
