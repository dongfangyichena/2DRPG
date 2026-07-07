using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 层级环境检测
/// </summary>
public class PhysicsCheck:MonoBehaviour
{
    public PlayerInputController  playerInputController;
    public float checkRaduis;
    public bool isGround;
    public LayerMask groundLayer;
    public Vector2 bottomOffset;
    public bool isWallRight;
    public bool isWallLeft;
    public bool isWall;
    public Vector2 rightOffect;
    public Vector2 leftOffect;
    public bool isPlayer;//判断是不是人物
    public SpriteRenderer sr;
    //方向
    public Vector3 faceDir;
    private void Awake()
    {
        if(isPlayer)
        playerInputController = GetComponent<PlayerInputController>();
        sr = GetComponent<SpriteRenderer>();
    }
    private void Update()
    {
        faceDir = new Vector3(sr.flipX ? 1 : -1, 0, 0);
        Check();
    }
    public void Check()
    {
        //地面检测

        isGround = Physics2D.OverlapCircle(
    (Vector2)transform.position + new Vector2(bottomOffset.x * faceDir.x, bottomOffset.y),
    checkRaduis,
    groundLayer
);
        //贴墙检测
        isWallLeft =Physics2D.OverlapCircle((Vector2)this.transform.position + leftOffect, checkRaduis, groundLayer);
        isWallRight = Physics2D.OverlapCircle((Vector2)this.transform.position + rightOffect, checkRaduis, groundLayer);
        if(isPlayer)
        isWall =( (isWallLeft && playerInputController.InputDriection.x < 0) || (isWallRight && playerInputController.InputDriection.x > 0)) && !isGround;
    }
    //范围图像显示
    private void OnDrawGizmosSelected()
    {
        float dir = faceDir.x;
        if (dir == 0) dir = 1;

        Gizmos.DrawWireSphere(
            (Vector2)transform.position + new Vector2(bottomOffset.x * dir, bottomOffset.y),
            checkRaduis
        );
 
        Gizmos.DrawWireSphere((Vector2)this.transform.position + leftOffect, checkRaduis);
        Gizmos.DrawWireSphere((Vector2)this.transform.position + rightOffect, checkRaduis);
    }
}
