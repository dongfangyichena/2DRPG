using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 地上掉落的物品
/// </summary>
public class DropItem : MonoBehaviour
{
    public string itemID;
    public int count = 1;
    public float pickRange = 1.5f;//多少范围就自动吸附了
    public float flySpeed = 5f;
    public SpriteRenderer sr;
    public Transform player;
    public bool canPick;

    private void Start()
    {
        sr= this.GetComponent<SpriteRenderer>();
        ItemSO so = InventoryManager.Instance.GetItemSO(itemID);
        if (so != null && sr != null) 
            sr.sprite = so.icon;
        //为了延迟一下，等他掉到地上再能拾取，不然出来的一瞬间就拾取了
        Invoke("EnablePick", 0.2f);
    }
    private void EnablePick() => canPick = true;
    private void Update()
    {
        if(!canPick)
            return;
        if (player == null)
        {
            GameObject p = GameObject.FindWithTag("Player");
            if (p != null) 
                player = p.transform;
        }
        if (player == null) 
            return;
        float distance = Vector2.Distance(transform.position,player.position);
        if (distance <= pickRange)
        {
            transform.position = Vector2.MoveTowards(transform.position, player.position, flySpeed * Time.deltaTime);//吸附过去了
            if (distance < 0.5f) 
                PickUp();
        }

    }
    /// <summary>
    /// 拾取的函数
    /// </summary>
    private void PickUp()
    {
        InventoryManager.Instance.AddItem(itemID, count);
        UIManager.Instance.GetPanel<GamePanel>()?.Refresh();
        Destroy(gameObject);
    }
}
