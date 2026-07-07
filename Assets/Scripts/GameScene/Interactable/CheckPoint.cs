using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 存档点
/// </summary>
public class CheckPoint : MonoBehaviour,IInteractable
{
    //复活的位置
    public Transform trans;
    public Sprite activeSprite;
    public SpriteRenderer sr;
    public int checkpointID;
    public bool isActivated;
    //获取角色物体
    public GameObject player;
    public PlayerCharacter character;
    public PlayerInputController playerInputController;
   private void Awake()
    {
        sr = this.transform.Find("Sprite").GetComponent<SpriteRenderer>();
        player = GameObject.FindWithTag("Player");
        character = player.GetComponent<PlayerCharacter>();
        playerInputController = player.GetComponent<PlayerInputController>();
    }
    private void Start()
    {
        if (GameState.Instance.activatedCheckpoints.Contains(checkpointID))
        {
            isActivated = true;
            sr.sprite = activeSprite;
            this.gameObject.tag = "Untagged";
        }
    }

    public void TriggerAction()
    {
        if (isActivated) 
            return;
        isActivated = true;
        GameState.Instance.activatedCheckpoints.Add(checkpointID);
        if (activeSprite != null) sr.sprite = activeSprite;
        this.gameObject.tag = "Untagged";

        SaveManager.Instance.SaveCurrentGame(trans.position, checkpointID);
    }
}
