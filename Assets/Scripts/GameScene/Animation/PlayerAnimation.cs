using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    public Animator animator;
    public Rigidbody2D rb;
    public PhysicsCheck physicsCheck;
    public PlayerInputController playerInputController;
    public void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        physicsCheck = GetComponent<PhysicsCheck>();
        playerInputController = GetComponent<PlayerInputController>();
    }
    private void OnEnable()
    {
        EventCenter.Instance.AddEventListener<Transform>(E_EventType.PlayerHurt, HurtTrigger);
    }
    public void Update()
    {
        SetAnimation();
    }
    public void SetAnimation()
    {
        animator.SetFloat("velocityX",Mathf.Abs(rb.velocity.x));
        animator.SetFloat("velocityY", rb.velocity.y);
        animator.SetBool("IsGround",physicsCheck.isGround);
        animator.SetBool("IsCrouch",playerInputController.IsCrouch);
        animator.SetBool("IsWall",physicsCheck.isWall);
        animator.SetBool("IsSlide",playerInputController.isSlide);
        animator.SetBool("IsAttack",playerInputController.isAttack);
        animator.SetBool("IsDie",playerInputController.isDie);
    }
    private void OnDisable()
    {
        EventCenter.Instance.RemoveEventListener<Transform>(E_EventType.PlayerHurt, HurtTrigger);
    }
    //¹¥»÷¶¯»­´¥·¢
    public void AttackTrigger()
    {
        animator.SetTrigger("Attack");
    }
    public void HurtTrigger(Transform attack)
    {
        animator.SetTrigger("Hurt");
    }

}
