using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/EnemyCharacterData")]
public class EnemyCharacterDataSO : CharacterDataSO
{
    public float knockbackForce = 8f;
    public float damage = 10f;
    public float normalSpeed;
    public float chaseSpeed;
    public float waitTime = 1f;


}
