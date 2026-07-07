using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName ="Data/PlayerCharacterData")]
public class PlayerCharacterDataSO : CharacterDataSO
{
    public float knockbackForce = 8f;
    public float Speed = 200;
    public float JumpForce = 16.5f;
    public float horizontalForce=10; 
    public float verticalForce=12;
    public float SlideDistance=3;
    public float SlideSpeed=5;
    public float maxEnergy = 100;
    public float costEnergy = 30;
    public float recoverEnergy = 15;
}
