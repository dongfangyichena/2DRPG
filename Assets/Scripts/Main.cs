using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Main : MonoBehaviour
{
    public GameObject questNPCPrefab;
    void Awake()
    {
        if (SaveManager.Instance.isContinue)
        {
            SaveData data = SaveManager.Instance.LoadData();
            GameState.Instance.LoadData(data);
            QuestManager.Instance.LoadFromData(data);
        }
        LuaEnvMgr.Instance.Init();
        HotfixBridge.Init(questNPCPrefab);
    }

    void Start()
    {
        try
        {
            LuaEnvMgr.Instance.DoLuaFile("spring_festival");
            LuaEnvMgr.Instance.DoString("OnLoad()");
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"[Main] 热更 Lua 加载失败，跳过：{e.Message}");
        }
        UIManager.Instance.ShowPanel<GamePanel>();
        if (SaveManager.Instance.isContinue)
        {
            
            StartCoroutine(SaveManager.Instance.RespawnPlayer());
        }
        //预加载物品
        StartCoroutine(PreloadInventory());
        IEnumerator PreloadInventory()
        {
            var handle = InventoryManager.Instance.LoadItemAssetsAsync();
            yield return handle;
            // 字典加载完毕，可以正常使用背包了
            //InventoryManager.Instance.AddItem("invincible_potion", 1);
        }

        
        /*  
         StartCoroutine(TestBag());

          IEnumerator TestBag()
          {
              yield return new WaitForSeconds(1f);  // 等 ItemSO 字典加载完
              InventoryManager.Instance.AddItem("health_potion", 3);
              InventoryManager.Instance.gold = 100;
              Debug.Log("测试物品已添加，按 B 打开背包查看");
          */
        //测试
        // QuestManager.Instance.AcceptRequest("KillBoar");

    }


    private void OnDestroy()
    {
        LuaEnvMgr.Instance.Dispose();
    }


}
