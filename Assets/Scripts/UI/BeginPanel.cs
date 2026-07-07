using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
/// <summary>
/// 开始面板的UI逻辑交互
/// </summary>
public class BeginPanel : BasePanel
{
    public Button btnStart;
    public Button btnGoOn;
    public Button btnSetting;
    public Button btnQuit;

    public override void Init()
    {
        //开始游戏按钮
        btnStart.onClick.AddListener(()=>
        {
            SaveManager.Instance.isContinue = false;
            UIManager.Instance.HidePanel<BeginPanel>();
            SceneLoader.Instance.LoadScene("GameScene");
        });
        //继续游戏按钮
        btnGoOn.onClick.AddListener(() =>
        {
            if (!SaveManager.Instance.isSave())
            {
                UIManager.Instance.GetPanel<TipPanel>().ChangeInfo("当前未有存档记录");
                UIManager.Instance.ShowPanel<TipPanel>();
            }
            SaveManager.Instance.isContinue = true;
            UIManager.Instance.HidePanel<BeginPanel>();
            SceneLoader.Instance.LoadScene(SaveManager.Instance.LoadData().SceneName);
        });
        //设置按钮
        btnSetting.onClick.AddListener(() =>
        {
            UIManager.Instance.ShowPanel<SettingPanel>();
        });
        btnQuit.onClick.AddListener(() =>
        {
            Application.Quit();
        });

    }
}
