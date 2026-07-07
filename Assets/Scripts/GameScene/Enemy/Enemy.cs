using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;
/// <summary>
/// 怪物的基类
/// </summary>
public class Enemy : MonoBehaviour
{
    public EnemyCharacterDataSO data;
    public Rigidbody2D rb;
    public Animator animator;
    public PhysicsCheck physicsCheck;
    public SpriteRenderer sr;
    public float currentSpeed;
    public Vector3 faceDir;//面朝的方向
    public bool isWait;//撞墙后等待
    public float waitTimeCounter;//计时器
    public Transform attacker;
    public bool isHurt;
    public bool isDead;
    //状态
    private BaseState currentState;
    protected BaseState patrolState;
    protected BaseState chaseState;
    protected BaseState skillState;
    //追击状态触发检测玩家
    public Vector2 centerOffset;
    public Vector2 checkSize;
    public float checkDistance;
    public LayerMask attackLayer;
    public Vector3 spwanPoint;

    //怪物追击计时器
    public float lostTime;
    public float lostTimeCounter;
    //怪物的ID
    public string enemyID;
    public Transform attackRoot;
    public virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        physicsCheck = GetComponent<PhysicsCheck>();
        sr = GetComponent<SpriteRenderer>();
        waitTimeCounter=data.waitTime;
        physicsCheck.Check();
        spwanPoint = transform.position;
    }
    private void OnEnable()
    {
        currentState = patrolState;
        currentState.OnEnter(this);
       // EventCenter.Instance.AddEventListener(E_EventType.EnemyDie,OnDie);
    }
    private void OnDisable()
    {
        //EventCenter.Instance.RemoveEventListener(E_EventType.EnemyDie, OnDie);
    }
    private void Update()
    {
        faceDir = new Vector3( sr.flipX ? 1 : -1,0,0);//实时获得方向
        currentState.OnLogicUpdate();
        TimeCounter();
    }
    private void FixedUpdate()
    {
        currentState.PhysicsUpdate();
        if (!isHurt && !isDead && !isWait)
            Move();
    }
    public virtual void Move()
    {
        rb.velocity = new Vector2(currentSpeed * faceDir.x *Time.deltaTime,rb.velocity.y);
    }
    //计时器
    public void TimeCounter()
    {
        if (isWait)
        {
            waitTimeCounter-=Time.deltaTime;
            if (waitTimeCounter <= 0)
            {
                isWait = false;
                waitTimeCounter = data.waitTime;
                sr.flipX = !sr.flipX;
            }
        }
        if (!FoundPlayer() && lostTimeCounter > 0)
        {
            lostTimeCounter -= Time.deltaTime;
        }
    }
    //受伤的处理
    public void OnDamage(Transform attack) 
    { 
        attacker=attack;
        //被攻击立即转身
        float dire = attack.position.x - transform.position.x;
        sr.flipX = dire > 0;
        isHurt =true;
        animator.SetTrigger("Hurt");
        Vector2 dir = new Vector2(transform.position.x - attack.position.x, 0).normalized;
        rb.velocity = new Vector2(0, rb.velocity.y);
        StartCoroutine(OnHurt(dir));
    }
    private IEnumerator OnHurt(Vector2 dir)
    {
        rb.AddForce(dir * data.hurtForce, ForceMode2D.Impulse);
        yield return new WaitForSeconds(0.5f);
        isHurt = false;
    }
    //死亡事件
    public virtual void OnDie()
    {
        gameObject.layer = 2;
        animator.SetBool("IsDead", true);
        isDead = true;
    }
    //销毁物体
    public void DestroyAfterAnimation()
    {
        Destroy(this.gameObject);
    }
    //检测玩家
    public virtual bool FoundPlayer()
    {
        return Physics2D.BoxCast(this.transform.position+(Vector3)centerOffset,checkSize,0,faceDir,checkDistance,attackLayer);
    }
    //画出图形
    public virtual void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position + (Vector3)centerOffset + new Vector3(checkDistance * faceDir.x, 0),0.2f);
    }
    public void SwitchState(E_NPCState state)
    {
        BaseState newState;
        switch (state)
        {
            case E_NPCState.PatrolState:
                newState = patrolState;
                break;
            case E_NPCState.ChaseState: 
                newState = chaseState; 
                break;
            case E_NPCState.SkillState:
                newState = skillState;
                break;
             default:
                newState=null;
                break;
        }
        currentState.OnExit();
        currentState = newState;
        currentState.OnEnter(this);
    }
    public virtual Vector3 GetNewPoint()
    {
        return transform.position;
    }

}
