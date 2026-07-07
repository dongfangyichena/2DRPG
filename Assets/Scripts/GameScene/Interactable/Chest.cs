using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chest : MonoBehaviour, IInteractable
{
    public Sprite openSprite;
    public Sprite closeSprite;
    public SpriteRenderer sr;
    public bool isClose;
    public GameObject dropItemPrefab;  // DropItem 预制体
    public DropEntry[] drops;
    public int chestID;
    private void Awake()
    {
        sr =this.GetComponent<SpriteRenderer>();
    }
    private void Start()
    {
        //直接读取
        if (GameState.Instance.openedChests.Contains(chestID))
        {
            sr.sprite = openSprite;
            isClose = true;
            this.gameObject.tag = "Untagged";
        }
    }
    private void OnEnable()
    {
        sr.sprite =isClose? openSprite:closeSprite;
    }
    public void TriggerAction()
    {
        OpenChest();
        MusicMgr.Instance.PlaySound("Chest");
    }
    private void OpenChest()
    {
        sr.sprite = openSprite;
        isClose = true;
        this.gameObject.tag = "Untagged";
        GameState.Instance.openedChests.Add(chestID);

        //弹出宝箱里的东西
        foreach (var drop in drops)
        {
            
            for (int i = 0; i < drop.count; i++)
            {
                GameObject obj = Instantiate(dropItemPrefab, transform.position, Quaternion.identity);
                DropItem di = obj.GetComponent<DropItem>();
                di.itemID = drop.itemID;
                di.count = 1;
               
                Rigidbody2D rb = obj.GetComponent<Rigidbody2D>();
                if (rb != null)//随机飞
                    rb.velocity = new Vector2(Random.Range(-2f, 3f), Random.Range(3f, 6f));
            }
        }
    }
}
