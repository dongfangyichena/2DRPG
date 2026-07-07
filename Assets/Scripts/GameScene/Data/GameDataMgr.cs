using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameDataMgr :BaseManager<GameDataMgr>
{
    public MusicData musicData;
    private GameDataMgr()
    {
        musicData = JsonMgr.Instance.LoadData<MusicData>("MusicData");
    }
    public void SaveMusicData()
    {
        JsonMgr.Instance.SaveData(musicData, "MusicData");
    }
}
