using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 记录场景内其他东西的状态，比如宝箱，存档点
/// </summary>
public class GameState : BaseManager<GameState>
{ 
    //数据量大的时候HashSet比List快
    public HashSet<int> openedChests = new HashSet<int>();
    public HashSet<int> activatedCheckpoints = new HashSet<int>();
    private GameState() { }

    //读档
    public void LoadData(SaveData data)
    {
        openedChests.Clear();
        if (data.openedChestIDs != null)
        {
            foreach (int id in data.openedChestIDs)
                openedChests.Add(id);
        }
        activatedCheckpoints.Clear();
        if (data.activatedCheckpoints != null)
            foreach (int id in data.activatedCheckpoints)
                activatedCheckpoints.Add(id);
    }
    //存档
    public void SaveData(SaveData data)
    {
        data.openedChestIDs = new List<int>(openedChests);
        data.activatedCheckpoints = new List<int>(activatedCheckpoints);
    }


}
