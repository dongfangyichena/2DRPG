using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainUI : MonoBehaviour
{
    void Start()
    {
        UIManager.Instance.ShowPanel<BeginPanel>();
        MusicMgr.Instance.PlayBKMusic("BKMusic");
    }

}
