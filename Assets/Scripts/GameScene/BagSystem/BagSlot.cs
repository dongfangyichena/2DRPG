using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 挂给格子，显示图标和数量
/// </summary>
public class BagSlot : MonoBehaviour,IBeginDragHandler, IEndDragHandler, IDragHandler, IDropHandler
{
    public Image icon;
    public TextMeshProUGUI countText;
    public int SlotIndex;//索引自己去定义
    public E_SlotType slotType;
    //拖拽功能的实现
    private static GameObject dragIconObj;   // 拖拽时跟随鼠标的临时图标
    private static BagSlot dragSource;       // 从哪个格子拖出的
    private static Canvas rootCanvas;        // 用于屏幕坐标转换

    private void Awake()
    {
        if (rootCanvas == null)
            rootCanvas = GetComponentInParent<Canvas>();
    }
    /// <summary>
    /// 获得相应的格子数据
    /// </summary>
    /// <returns></returns>
    private ItemData GetSlotData()
    {
        if (slotType == E_SlotType.Bag)
        {
            if (SlotIndex < InventoryManager.Instance.BagItem.Count)
                return InventoryManager.Instance.BagItem[SlotIndex];
        }
        else
        {
            if (SlotIndex < InventoryManager.Instance.SlotItem.Count)
                return InventoryManager.Instance.SlotItem[SlotIndex];
        }
        return null;
    }

   /// <summary>
   /// 开始拖拽，拖拽的时候我们要创造一个临时的图标
   /// </summary>
   /// <param name="eventData"></param>
    public void OnBeginDrag(PointerEventData eventData)
    {
       ItemData data = GetSlotData();
       if (data == null || data.count <= 0) //证明是空格子
            return;
        if (rootCanvas == null)
            rootCanvas = FindObjectOfType<Canvas>();
        dragSource =this;
       dragIconObj = new GameObject("DragIcon");
       dragIconObj.transform.SetParent(rootCanvas.transform,false);
       Image dragImg = dragIconObj.AddComponent<Image>();
        dragImg.sprite=icon.sprite;
        dragImg.raycastTarget=false;
        dragImg.SetNativeSize();

    }
    //拖拽中
    public void OnDrag(PointerEventData eventData)
    {
        if (dragIconObj != null)
            dragIconObj.transform.position = eventData.position;//跟随移动即可
    }
    //结束拖拽
    //加功能当拖拽出面板范围外则丢弃
    public void OnEndDrag(PointerEventData eventData)//销毁拖拽中的临时物品
    {
        if (dragSource == null) 
            return;
        BagSlot slot=null;
        List<RaycastResult>results=new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);
        foreach (var r in results)
        {
            slot = r.gameObject.GetComponent<BagSlot>();
            if (slot != null &&slot != this) 
                break;
        }
        //没拖到格子就扔掉
        if (slot == null)
        {
            ItemData data = dragSource.GetSlotData();
            if (data != null && data.count > 0)
            {
                int cnt = data.count;
                E_SlotType st = dragSource.slotType;
                int idx = dragSource.SlotIndex;
                var list = st == E_SlotType.Bag ? InventoryManager.Instance.BagItem : InventoryManager.Instance.SlotItem;

                if (cnt <= 1)
                {
                    list[idx] = null;
                }
                else
                {
                    DropCountPanel panel = UIManager.Instance.ShowPanel<DropCountPanel>();
                    panel.Open(cnt, dropCount =>
                    {
                        list[idx].count -= dropCount;
                        if (list[idx].count <= 0) list[idx] = null;
                        RefreshAllPanels();
                    });
                }
            }
        }

        RefreshAllPanels();

        if (dragIconObj != null)
        {
            Destroy(dragIconObj);
            dragIconObj = null;
        }
        StartCoroutine(ClearDragSource());
    }
    private IEnumerator ClearDragSource()
    {
        yield return null;  // 等一帧
        dragSource = null;
    }
    //拖拽物品的接收和释放
    public void OnDrop(PointerEventData eventData)
    {

        if (dragSource == null || dragSource == this)
        {
            return;
        }
        ItemData sourceData = dragSource.GetSlotData();
        if (sourceData == null || sourceData.count <= 0) 
            return;
        //背包拖到快捷栏
        if (dragSource.slotType == E_SlotType.Bag && slotType == E_SlotType.Quick)
        {
            InventoryManager.Instance.SetSlot(this.SlotIndex, dragSource.SlotIndex);
        }
        //快捷栏到快捷栏拖动
        else if (dragSource.slotType == E_SlotType.Quick && slotType == E_SlotType.Quick)
        {
            ItemData targetData = GetSlotData();
            InventoryManager.Instance.SlotItem[dragSource.SlotIndex] = targetData;
            InventoryManager.Instance.SlotItem[this.SlotIndex] = sourceData;
        }
        //背包拖到背包
        else if (dragSource.slotType == E_SlotType.Bag && slotType == E_SlotType.Bag)
        {
            ItemData targetData = GetSlotData();
            InventoryManager.Instance.BagItem[dragSource.SlotIndex] = targetData;
            InventoryManager.Instance.BagItem[this.SlotIndex] = sourceData;
        }
        //快捷栏拖到背包
        else if (dragSource.slotType == E_SlotType.Quick && slotType == E_SlotType.Bag)
        {
            ItemData targetData = GetSlotData();
            InventoryManager.Instance.SlotItem[dragSource.SlotIndex] = targetData;
            InventoryManager.Instance.BagItem[this.SlotIndex] = sourceData;
        }

        if (dragIconObj != null)
        {
            Destroy(dragIconObj);
            dragIconObj = null;
        }
        dragSource = null;
        RefreshAllPanels();
    }
    //刷新
    private void RefreshAllPanels()
    {
        BagPanel bagPanel = UIManager.Instance.GetPanel<BagPanel>();
        if (bagPanel != null) bagPanel.Refresh();

        GamePanel gamePanel = UIManager.Instance.GetPanel<GamePanel>();
        if (gamePanel != null) gamePanel.Refresh();
    }
    /// <summary>
    /// 刷新格子的显示
    /// </summary>
    /// <param name="data">物品数据</param>
    public void RefreshGrid(ItemData data)
    {
        if (data == null || data.count <= 0)
        {
            icon.gameObject.SetActive(false);
            countText.gameObject.SetActive(false);
            return;
        }
        ItemSO so = InventoryManager.Instance.GetItemSO(data.itemID);
        if (so != null)
        {
            icon.sprite=so.icon;
            icon.gameObject.SetActive(true);
            countText.text = data.count > 1 ? data.count.ToString() : "";
            countText.gameObject.SetActive(data.count > 1);

        }
    }

}
