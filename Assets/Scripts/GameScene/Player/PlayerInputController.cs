using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
/// <summary>
/// 角色的操作相关
/// </summary>
public class PlayerInputController : MonoBehaviour
{
    public PlayerCharacterDataSO data;//SO数据配置
    public Vector2 InputDriection;
    public PlayerController inputController;
    public Rigidbody2D rb;
    public SpriteRenderer sr;
    public PhysicsCheck physicsCheck;
    public float RunSpeed;
    public bool IsCrouch;
    public float Speed = 200;
    public float WalkSpeed => Speed / 2.5f;
    public CapsuleCollider2D capsuleCollider;
    public Vector2 oginalOffect;
    public Vector2 oginalSize;
    public PhysicsMaterial2D Normal;
    public PhysicsMaterial2D Common;
    public bool wallJump;//用来判断当跳的时候禁用Move
    //滑铲
    public bool isSlide;
    //滑铲能量相关
    public float currentEnergy;
    //三段攻击相关
    public bool isAttack;
    public PlayerAnimation playerAnimation;
    //受伤标识
    public bool isHurt;
    //死亡表示
    public bool isDie;
    //攻击点
    public Transform attackRoot;
    public Sign sign;
    private void Awake()
    {
        RunSpeed = Speed;
        inputController = new PlayerController();
        rb = this.GetComponent<Rigidbody2D>();
        sr = this.GetComponent<SpriteRenderer>();
        physicsCheck = this.GetComponent<PhysicsCheck>();
        capsuleCollider = this.GetComponent<CapsuleCollider2D>();
        playerAnimation = this.GetComponent<PlayerAnimation>();
        sign=GetComponentInChildren<Sign>();
        oginalOffect = capsuleCollider.offset;
        oginalSize = capsuleCollider.size;
        inputController.GamePlay.Jump.started += Jump;
        //强制走路按键
        inputController.GamePlay.WalkButton.performed += ctx =>
        {
            if (physicsCheck.isGround)
            {
                data.Speed = WalkSpeed;
            }
        };
        inputController.GamePlay.WalkButton.canceled += ctx =>
        {
            if (physicsCheck.isGround)
            {
                Speed = RunSpeed;
            }
        };
        //滑铲相关
        inputController.GamePlay.Slide.started += Slider;
        currentEnergy = data.maxEnergy;
        //攻击相关
        inputController.GamePlay.Attack.started += PlayerAttack;
        //交互相关
        inputController.GamePlay.Interactable.started += OnConfirm;
        //打开背包
        inputController.GamePlay.Bag.started += ctx =>
        {
            UIManager.Instance.ShowPanel<BagPanel>();
        };
        //快捷栏
        inputController.GamePlay.QuickSlot.started += ctx =>
        {
            string keyName = ctx.control.name;
            int index = -1;
            switch (keyName)
            {
                case "1": index = 0; 
                    break;
                case "2": index = 1; 
                    break;
                case "3": index = 2; 
                    break;
                case "4": index = 3; 
                    break;
            }
            if (index >= 0)
            {
                BaseCharacter player=GetComponent<BaseCharacter>();
                InventoryManager.Instance.UseSlot(index,player);
                BagPanel panel = UIManager.Instance.GetPanel<BagPanel>();
                if (panel != null)
                    panel.Refresh();
               GamePanel gamePanel = UIManager.Instance.GetPanel<GamePanel>();
                gamePanel.Refresh();
            }

        };
        //打开设置
        inputController.GamePlay.Setting.started += ctx =>
        {
            UIManager.Instance.ShowPanel<SettingPanel>();
        };
        //打开任务面板
        inputController.GamePlay.Quest.started += ctx =>
        {
            UIManager.Instance.ShowPanel<QuestPanel>();
        };
        if (PlayerPrefs.HasKey("KeyBindings"))
        {
            inputController.asset.LoadBindingOverridesFromJson(
                PlayerPrefs.GetString("KeyBindings")
            );
        }

    }

    private void Jump(InputAction.CallbackContext context)
    {
        if (!physicsCheck.isGround && physicsCheck.isWall)
        {
            // 弹离墙的方向
            float dir = physicsCheck.isWallRight ? -1 : 1;
            rb.velocity = new Vector2(dir * data.horizontalForce, data.verticalForce);
            wallJump = true;
        }

        //普通的跳跃
        if (physicsCheck.isGround)
        {
            rb.AddForce(this.transform.up * data.JumpForce, ForceMode2D.Impulse);
        }

    }

    private void OnEnable()
    {
        inputController.Enable();
        EventCenter.Instance.AddEventListener<Transform>(E_EventType.PlayerHurt,GetHurt);
        EventCenter.Instance.AddEventListener(E_EventType.PlayerDie, PlayerDead);
    }
    private void OnDisable()
    {
        inputController.Disable();
        EventCenter.Instance.RemoveEventListener<Transform>(E_EventType.PlayerHurt, GetHurt);
        EventCenter.Instance.RemoveEventListener(E_EventType.PlayerDie, PlayerDead);
    }
    private void Update()
    {
        InputDriection = inputController.GamePlay.Move.ReadValue<Vector2>();
        ChangeMaterial();
        //更新UI
        UIManager.Instance.GetPanel<GamePanel>().UpdateEnergyBar(currentEnergy,data.maxEnergy);
    }
    private void FixedUpdate()
    {
        if(!isHurt)
        Move();
        //下滑时减速
        if (physicsCheck.isWall && rb.velocity.y < 0)
        {
            rb.velocity = new Vector2(rb.velocity.x, -2f);
        }
        AttackRootFlip();
        RecoverEnergy();
    }
    /// <summary>
    /// 角色移动翻转相关
    /// </summary>
    public void Move()
    {
        if (!IsCrouch && !wallJump && !isSlide)
        {
            rb.velocity = new Vector2(InputDriection.x * Speed * Time.deltaTime, rb.velocity.y);
        }
        if (InputDriection.x > 0)
        {
            sr.flipX = false;
        }
        else if (InputDriection.x < 0)
        {
            sr.flipX = true;
        }
        //下蹲动作
        IsCrouch = InputDriection.y < -0.5f && physicsCheck.isGround;
        if (IsCrouch)
        {
            capsuleCollider.offset = new Vector2(capsuleCollider.offset.x, 0.89f);
            capsuleCollider.size = new Vector2(capsuleCollider.size.x, 1.72f);
        }
        else
        {
            //蹲下时候碰撞体变小
            capsuleCollider.offset = oginalOffect;
            capsuleCollider.size = oginalSize;
        }
        if (wallJump && rb.velocity.y < 0)
        {
            wallJump = false;
        }
    }

    /// <summary>
    /// 跳跃时切换光滑材质挂墙，在地面是再切换回去
    /// </summary>
    public void ChangeMaterial()
    {
        if (!physicsCheck.isGround)
        {
            rb.sharedMaterial = Normal;
        }
        else
        {
            rb.sharedMaterial = Common;
        }

    }
    //滑铲的逻辑处理
    public void Slider(InputAction.CallbackContext context)
    {
        if (isSlide || !physicsCheck.isGround || currentEnergy < data.costEnergy)
            return;
        currentEnergy -= data.costEnergy;
        StartCoroutine(SliderCorourtine());

    }
    //协程函数
    private IEnumerator SliderCorourtine()
    {
        isSlide = true;
        //改变碰撞体
        capsuleCollider.offset = new Vector2(capsuleCollider.offset.x, 0.89f);
        capsuleCollider.size = new Vector2(capsuleCollider.size.x, 1.72f);
        float dir = sr.flipX ? -1f : 1f;
        Vector2 startPos = this.transform.position;
        float timeout = 0.5f;          // 最多滑 0.5 秒
        float elapsed = 0f;

        while (Vector2.Distance(startPos, transform.position) < data.SlideDistance && elapsed < timeout)
        {
            rb.velocity = new Vector2(dir * data.SlideSpeed, rb.velocity.y);
            elapsed += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        // 恢复碰撞体
        capsuleCollider.offset = oginalOffect;
        capsuleCollider.size = oginalSize;
        isSlide = false;
    }
    //回复能量
    public void RecoverEnergy()
    {
        if (!isSlide && currentEnergy < data.maxEnergy)
        {
            currentEnergy += data.recoverEnergy * Time.deltaTime;
            currentEnergy = Mathf.Min(currentEnergy, data.maxEnergy);
        }
    }
        
    //三段攻击
    private void PlayerAttack(InputAction.CallbackContext context)
    {
        playerAnimation.AttackTrigger();
        isAttack = true;
    }
    public void GetHurt(Transform attack)
    {
        isHurt = true;
        rb.velocity=Vector2.zero;
        Vector2 dir = new Vector2((this.transform.position.x-attack.position.x),0).normalized;
        rb.AddForce(dir*data.hurtForce,ForceMode2D.Impulse);

    }
    public void PlayerDead()
    {
        if(isDie)return;
        isDie = true;
        inputController.GamePlay.Disable();
        StartCoroutine(ShowDeathPanelAfterDelay());
        
    }
    //待死亡动画播放完毕再切换面板
    IEnumerator ShowDeathPanelAfterDelay()
    {
        yield return new WaitForSeconds(1f);
        UIManager.Instance.ShowPanel<GameOverPanel>();
    }
    //翻转攻击点
    public void AttackRootFlip()
    {
        if (InputDriection.x > 0)
        {
            sr.flipX = false;
            attackRoot.localScale = Vector3.one;        // 正常朝向
        }
        else if (InputDriection.x < 0)
        {
            sr.flipX = true;
            attackRoot.localScale = new Vector3(-1, 1, 1);  // X 反向
        }
    }
    //交互点击触发
    private void OnConfirm(InputAction.CallbackContext obj)
    {
        if (sign.canPress)
        {
           sign.targetItem.TriggerAction();
        }
    }
    //音效事件
    public void PlaySoundAttack1()
    {
        MusicMgr.Instance.PlaySound("attack1");
    }
    public void PlaySoundAttack2()
    {
        MusicMgr.Instance.PlaySound("attack2");
    }

}
