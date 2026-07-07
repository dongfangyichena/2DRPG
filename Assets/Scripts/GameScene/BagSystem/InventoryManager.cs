using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
/// <summary>
/// 背包管理器
/// </summary>
public class InventoryManager : BaseManager<InventoryManager>
{
    public const int BagSize = 12;
    public const int SlotSize = 4;
    public List<ItemData> BagItem = new List<ItemData>();
    public List<ItemData> SlotItem = new List<ItemData>();
    public int gold;
    public Dictionary<string, ItemSO> ItemDic = new Dictionary<string, ItemSO>();//物品字典，通过ID查数据
    public bool isItemDictLoaded { get; private set; } = false;

    private InventoryManager()
    {
        //初始化格子
        for (int i = 0; i < BagSize; i++)
        {
            BagItem.Add(null);
        }
        for (int i = 0; i < SlotSize; i++)
        {
            SlotItem.Add(null);
        }

    }
    /// <summary>
    /// 初始化字典,采用Addressable异步加载,游戏开始的时候进行预加载
    /// </summary>
    public AsyncOperationHandle<IList<ItemSO>> LoadItemAssetsAsync()
    {
        AsyncOperationHandle<IList<ItemSO>> handle = Addressables.LoadAssetsAsync<ItemSO>("Items", null);
        handle.Completed += ((op) =>
        {
            if (op.Status == AsyncOperationStatus.Succeeded)
            {
                ItemDic.Clear();
                foreach (var item in op.Result)
                {
                    if (string.IsNullOrEmpty(item.ItemID) || ItemDic.ContainsKey(item.ItemID))
                        continue;
                    ItemDic.Add(item.ItemID, item);
                }
                isItemDictLoaded = true;
            }
        });
        return handle;
    }
    /// <summary>
    /// 获取SO配置
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public ItemSO GetItemSO(string id)
    {
        if (!isItemDictLoaded)
            return null;
        ItemDic.TryGetValue(id, out ItemSO so);
        return so;
    }
    /// <summary>
    /// 增加物品
    /// </summary>
    /// <param name="itemID"></param>
    /// <param name="count"></param>

    public bool AddItem(string itemID, int count)
    {
        ItemSO so = GetItemSO(itemID);
        if (so == null)
        {
            return false;
        }
        int remaining = count;//待叠加的物品数量
        //叠加格子
        for (int i = 0; i < SlotItem.Count; i++)
        {
            if (remaining <= 0) break;
            ItemData slot = SlotItem[i];
            if (slot != null && slot.itemID == itemID && slot.count < so.maxStack)
            {
                int canAdd = so.maxStack - slot.count;
                int add = Mathf.Min(canAdd, remaining);
                slot.count += add;
                remaining -= add;
            }
        }
        for (int i = 0; i < BagItem.Count; i++)
        {
            if (remaining <= 0)//满咯
                break;
            ItemData slot = BagItem[i];
            if (slot != null && slot.itemID == itemID && slot.count < so.maxStack)
            {
                int canAdd = so.maxStack - slot.count;
                int AddAmount = Mathf.Min(canAdd, remaining);
                slot.count += AddAmount;
                remaining -= AddAmount;
            }
        }
        //不叠加直接放的格子
        for (int i = 0; i < BagItem.Count; i++)
        {
            if (remaining <= 0)
                break;
            if (BagItem[i] == null)
            {
                int AddAmount = Mathf.Min(so.maxStack, remaining);
                BagItem[i] = new ItemData { itemID = itemID, count = AddAmount };
                remaining -= AddAmount;
            }
        }
        if (remaining > 0)
        {
            return false;//背包满咯
        }
        QuestManager.Instance.UpdateProgress(itemID, count);
        UIManager.Instance.GetPanel<GamePanel>()?.Refresh();
        return true;
    }
    /// <summary>
    /// 移除物品
    /// </summary>
    /// <param name="itemID"></param>
    /// <param name="count">需要移除的数量</param>
    /// <returns></returns>

    public bool RemoveItem(string itemID, int count)
    {
        int total = 0;
        foreach (ItemData slot in BagItem)
        {
            if (slot != null && slot.itemID == itemID)
                total += slot.count;
        }
        foreach (ItemData slot in SlotItem)
        {
            if (slot != null && slot.itemID == itemID)
                total += slot.count;
        }
        if (total < count)
        {
            return false;//数量不足
        }
        int remaining = count;//待移除的数量
        //扣背包
        for (int i = BagItem.Count - 1; i >= 0; i--)
        {
            if (remaining <= 0)
                break;
            ItemData slot = BagItem[i];
            if (slot != null && slot.itemID == itemID)
            {
                if (slot.count <= remaining)
                {
                    remaining -= slot.count;
                    BagItem[i] = null;
                }
                else
                {
                    slot.count -= remaining;
                    remaining = 0;
                }
            }
        }
        //扣快捷栏的
        for (int i = SlotItem.Count - 1; i >= 0; i--)
        {
            if (remaining <= 0) break;
            ItemData slot = SlotItem[i];
            if (slot != null && slot.itemID == itemID)
            {
                if (slot.count <= remaining)
                {
                    remaining -= slot.count;
                    SlotItem[i] = null;
                }
                else
                {
                    slot.count -= remaining;
                    remaining = 0;
                }
            }
        }
        return true;
    }
    /// <summary>
    /// 获取物品的数量
    /// </summary>
    /// <param name="itemID"></param>
    /// <returns></returns>
    public int GetItemCount(string itemID)
    {
        int total = 0;
        foreach (var slot in BagItem)
        {

            if (slot != null && slot.itemID == itemID)
                total += slot.count;
        }
        return total;
    }
    /// <summary>
    /// 快捷栏切换索引
    /// </summary>
    /// <param name="SlotIndex">快捷栏格子的索引</param>
    /// <param name="BagIndex">背包的索引</param>
    public void SetSlot(int SlotIndex, int BagIndex)
    {
        if (SlotIndex < 0 || SlotIndex >= SlotSize || BagIndex < 0 || BagIndex >= BagSize)
            return;
        //交换位置
        ItemData temp = SlotItem[SlotIndex];
        SlotItem[SlotIndex] = BagItem[BagIndex];
        BagItem[BagIndex] = temp;
    }
    //清除快捷栏
    public void ClearSlot(int SlotIndex)
    {
        if (SlotIndex < 0 || SlotIndex >= SlotSize)
            return;
        SlotItem[SlotIndex] = null;
    }
    /// <summary>
    /// 快捷栏对应的位置
    /// </summary>
    /// <param name="index"></param>
    /// <param name="player"></param>
    public void UseSlot(int index, BaseCharacter player)
    {
        if (index < 0 || index >= SlotSize)
            return;
        ItemData slot=SlotItem[index];
        if (slot == null)
            return;
        ItemSO so = GetItemSO(slot.itemID);
        if (so == null) 
            return;
        switch (so.itemType)
        {
            case ItemType.Consumable:
                ConsumableSO consumableSO = (ConsumableSO)so;
                if (consumableSO != null)
                {
                    consumableSO.Use(player);//在SO配置文件我们写好的方法
                    if (consumableSO.ItemID == "invincible_potion")
                    {
                        player.StartCoroutine(InvincibleCoroutine(player));
                    }
                    MusicMgr.Instance.PlaySound("Water");
                    if (consumableSO.Energy > 0)
                    {
                        PlayerInputController pc = player.GetComponent<PlayerInputController>();
                        if (pc != null)
                            pc.currentEnergy = Mathf.Min(pc.currentEnergy + consumableSO.Energy, pc.data.maxEnergy);
                    }
                    slot.count--;
                    if (slot.count <= 0)
                    {
                        SlotItem[index] = null;
                        for (int i = 0; i < BagItem.Count; i++)
                        {
                            if (BagItem[i] == slot)
                            {
                                BagItem[i] = null;
                                break;
                            }
                        }
                    }
                }
                break;
                //待完善功能
            case ItemType.Equipment:
                Debug.Log($"[InventoryManager] 装备物品 {so.ItemName}（装备功能待实现）");
                break;

            case ItemType.QuestItem:
                Debug.Log($"[InventoryManager] 任务道具 {so.ItemName} 不能直接使用");
                break;
        }

    }
    /// <summary>
    /// 存档
    /// </summary>
    /// <param name="data"></param>
    public void SaveData(SaveData data)
    {
        data.gold = gold;
        data.items = new List<ItemData>();
        //背包
        foreach (var slot in BagItem)
        {
            if (slot != null)
                data.items.Add(new ItemData { itemID = slot.itemID, count = slot.count });
            else
                data.items.Add(null);
        }
        data.quickItems = new List<ItemData>();
        //快捷栏
        foreach (var slot in SlotItem)
        {
            if (slot != null)
                data.quickItems.Add(new ItemData { itemID = slot.itemID, count = slot.count });
            else
                data.quickItems.Add(null);
        }
    }
    /// <summary>
    /// 读档
    /// </summary>
    /// <param name="data"></param>
    public void LoadData(SaveData data)
    {
        gold = data.gold;
        BagItem.Clear();
        if (data.items != null && data.items.Count > 0)
        {
            for (int i = 0; i <BagSize; i++)
            {
                if(i < data.items.Count && data.items[i] != null)
                    BagItem.Add(new ItemData { itemID = data.items[i].itemID, count = data.items[i].count });
                else
                    BagItem.Add(null);
            }
        }
        else
        {
            for (int i = 0; i < BagSize; i++)
               BagItem.Add(null);
        }
        SlotItem.Clear();
        if (data.quickItems != null && data.quickItems.Count > 0)
        {
            for (int i = 0; i < SlotSize; i++)
            {
                if (i < data.quickItems.Count && data.quickItems[i] != null)
                    SlotItem.Add(new ItemData { itemID = data.quickItems[i].itemID, count = data.quickItems[i].count });
                else
                    SlotItem.Add(null);
            }
        }
        else
        {
            for (int i = 0; i < SlotSize; i++)
                SlotItem.Add(null);
        }
    }
    private IEnumerator InvincibleCoroutine(BaseCharacter player)
    {
        player.invulnerable = true;
        player.invulnerableTime = 5f;  // 5秒无敌

        // 给角色闪一闪表示无敌
        var sr = player.GetComponent<SpriteRenderer>();
        float timer = 0f;
        while (timer < 5f)
        {
            sr.color = new Color(1, 1, 1, Mathf.PingPong(timer * 10f, 1f));
            timer += Time.deltaTime;
            yield return null;
        }
        sr.color = Color.white;
        player.invulnerable = false;
    }

}
