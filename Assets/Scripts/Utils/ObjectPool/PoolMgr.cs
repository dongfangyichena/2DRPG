using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 抽屉对象的数据结构
/// </summary>
public class PoolData
{
    private Stack<GameObject>dataStack= new Stack<GameObject>();//存储没有使用过的对象
    private List<GameObject>usedList= new List<GameObject>();//存储使用过的对象
    private int maxNum;//场景同时存在的上限
    private GameObject rootObj;//布局管理
    public int Count => dataStack.Count;
    public int UsedCount => usedList.Count;
    //判断是否需要实例化新的，如果正在使用的数量小于最大容量，就需要实例化
    public bool NeedCreate => usedList.Count < maxNum;
    public PoolData(GameObject root,string name,GameObject usedObj)
    {
        if (PoolMgr.isOpenLayout)
        {
            //创建抽屉父对象
            rootObj = new GameObject(name);
            //和柜子父对象建立父子关系
            rootObj.transform.SetParent(root.transform);
        }
        PushUsedList(usedObj);

        PoolObj poolObj = usedObj.GetComponent<PoolObj>();
        if (poolObj == null)
        {
            Debug.LogError("请为使用缓存池功能的预设体对象挂载PoolObj脚本 用于设置数量上限");
            return;
        }
        //记录上限数量值
        maxNum = poolObj.maxNum;
    }
    /// <summary>
    /// 从抽屉中弹出数据
    /// </summary>
    /// <returns></returns>
    public GameObject Pop()
    {
        GameObject obj;
        if (Count > 0)
        {
            obj = dataStack.Pop();
            usedList.Add(obj);
        }
        else 
        {
            //如果当前没有，我们就把正在使用的最开始放入的物品使用时间最长的拿来用
            obj = usedList[0];
            usedList.RemoveAt(0);
            usedList.Add(obj);
        }
        //激活对象
        obj.SetActive(true);
        //断开父子关系
        if (PoolMgr.isOpenLayout)
            obj.transform.SetParent(null);

        return obj;
    }
    /// <summary>
    /// 将数据放进抽屉里
    /// </summary>
    /// <param name="obj"></param>
    public void Push(GameObject obj)
    {
        obj.SetActive(false);
        if (PoolMgr.isOpenLayout)
            obj.transform.SetParent(rootObj.transform);
        dataStack.Push(obj);
        usedList.Remove(obj);
    }
    public void PushUsedList(GameObject obj)
    {
        usedList.Add(obj);
    }

}
/// <summary>
/// 对象池模块
/// </summary>
public class PoolMgr :BaseManager<PoolMgr>
{
    //字典来做抽屉来进行对象的查找
    private Dictionary<string, PoolData> poolDic = new Dictionary<string, PoolData>();
    private GameObject poolObj;
    public static bool isOpenLayout = true;
    private PoolMgr() { }
    //从抽屉里拿取
    public GameObject GetObj(string name)
    {
        if (poolObj == null && isOpenLayout)
            poolObj = new GameObject("Pool");
        GameObject obj;
        if (!poolDic.ContainsKey(name) || (poolDic[name].Count == 0 && poolDic[name].NeedCreate))
        {
            obj = GameObject.Instantiate(Resources.Load<GameObject>(name));
            obj.name = name;
            if (!poolDic.ContainsKey(name))
                poolDic.Add(name, new PoolData(poolObj, name, obj));
            else
                poolDic[name].PushUsedList(obj);
        }
        else
        {
            obj = poolDic[name].Pop();
        }
        return obj;

    }
    //放入对象
    public void PushObj(GameObject obj)
    {
        if (poolObj == null && isOpenLayout)
            poolObj = new GameObject("Pool");
        if (!poolDic.ContainsKey(obj.name)) 
            return;
        poolDic[obj.name].Push(obj);

    }
    public void ClearPool()
    {
        poolDic.Clear();
        poolObj = null;
    }

}
