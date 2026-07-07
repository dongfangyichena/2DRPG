using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
/// <summary>
/// 死亡时游戏结束的面板
/// </summary>
public class GameOverPanel : BasePanel
{
    public Button btnReStart;
    public Button btnQuit;
    public override void Init()
    {
        btnReStart.onClick.AddListener(() =>
        {
            //回到最近的存档点
            UIManager.Instance.HidePanel<GameOverPanel>();
            StartCoroutine(SaveManager.Instance.RespawnPlayer());
        });
        btnQuit.onClick.AddListener(() =>
        {
            SceneLoader.Instance.LoadScene("BeginScene");
            UIManager.Instance.HidePanel<GameOverPanel>();
            UIManager.Instance.HidePanel<GamePanel>();
            //场景切换
        });
    }
}
