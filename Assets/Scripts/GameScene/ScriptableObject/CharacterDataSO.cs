using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/Character Data")]
public class CharacterDataSO : ScriptableObject
{
    public int maxHP = 100;
    public float invincibleDuration = 0.5f;
    public float hurtForce;
}