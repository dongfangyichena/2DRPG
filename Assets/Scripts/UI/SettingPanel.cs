using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// 按键的数据结构类
/// </summary>
[System.Serializable]
public class KeyBindEntry
{
    public string actionName;       
    public int bindingIndex;        // 改第几个绑定（Move 复合绑定分 0=上,1=下,2=左,3=右）
    public TextMeshProUGUI keyDisplayText;     // 显示当前按键的 Text
    public Button rebindButton;     // "改键" 按钮
    public string groupName;
}
public class SettingPanel : BasePanel
{
    public Toggle ToggleSettingMusic;
    public Toggle ToggleSettingControl;
    public Toggle MusicToggle;
    public Toggle SoundToggle;
    public Slider MusicSlider;
    public Slider SoundSlider;
    public Button btnQuit;
    public Button btnClose;

    public KeyBindEntry[] keyBindEntries;   // Inspector 里填 10 个条目
    public Button btnSaveBindings;          // 保存按钮
    public Button btnResetBindings;         // 恢复默认按钮

    private InputActionAsset inputAsset;    // 缓存 InputActionAsset

    public GameObject ControlSetting;
    public GameObject MusicSetting;
    private InputActionAsset GetInputAsset()
    {
        var player = GameObject.FindWithTag("Player");
        if (player != null)
            return player.GetComponent<PlayerInputController>().inputController.asset;

        if (inputAsset == null)
            inputAsset = new PlayerController().asset;
        return inputAsset;
    }
    public override void Init()
    {
        #region
        btnQuit.onClick.AddListener(() =>
        {
            UIManager.Instance.HidePanel<SettingPanel>();
        });
        btnClose.onClick.AddListener(() =>
        {
            var player = GameObject.FindWithTag("Player");
            Vector3 pos = player != null ? player.transform.position : Vector3.zero;
            SaveManager.Instance.SaveCurrentGame(pos);
            Time.timeScale = 1;
            UIManager.Instance.HidePanel<SettingPanel>();
            UIManager.Instance.HidePanel<GamePanel>();
            SceneLoader.Instance.LoadScene("BeginScene");
        });
        // BGM 音量
        MusicSlider.onValueChanged.AddListener(v =>
        {
            GameDataMgr.Instance.musicData.musicValue = v;
            MusicMgr.Instance.ChangeBKMusicValue(v);
            GameDataMgr.Instance.SaveMusicData();
        });

        // SFX 音量
        SoundSlider.onValueChanged.AddListener(v =>
        {
            GameDataMgr.Instance.musicData.soundValue = v;
            MusicMgr.Instance.ChangeSoundValue(v);
            GameDataMgr.Instance.SaveMusicData();
        });

        // BGM 开关
        MusicToggle.onValueChanged.AddListener(isOn =>
        {
            GameDataMgr.Instance.musicData.musicOpen = isOn;
            MusicMgr.Instance.ToggleBKMusic(isOn);
            GameDataMgr.Instance.SaveMusicData();
        });

        // SFX 开关
        SoundToggle.onValueChanged.AddListener(isOn =>
        {
            GameDataMgr.Instance.musicData.soundOpen = isOn;
            MusicMgr.Instance.PlayOrPauseSound(isOn);
            GameDataMgr.Instance.SaveMusicData();
        });
        #endregion

        //设置面板的部分
       
        foreach (var entry in keyBindEntries)
        {
            var action = GetInputAsset().FindAction(entry.actionName);
            if (action == null)
                continue;
            string rawPath = action.bindings[entry.bindingIndex].effectivePath;
            entry.keyDisplayText.text = rawPath.Replace("<Keyboard>/", "").Replace("<keyboard>/", "");
            entry.rebindButton.onClick.AddListener(() =>
            {
                StartRebind(entry, action);
            });
        }
        //保存
        btnSaveBindings.onClick.AddListener(() =>
        {
            PlayerPrefs.SetString("KeyBindings", GetInputAsset().SaveBindingOverridesAsJson());
            PlayerPrefs.Save();
        });
        //重置按键
        btnResetBindings.onClick.AddListener(() =>
        {
            GetInputAsset().RemoveAllBindingOverrides();
            PlayerPrefs.DeleteKey("KeyBindings");
            RefreshAllDisplayText();
        });
        // 页签切换
        ToggleSettingMusic.onValueChanged.AddListener(isOn =>
        {
            if (isOn)
            {
                ToggleSettingControl.isOn = false;
                MusicSetting.SetActive(true);
                ControlSetting.SetActive(false);
            }
        });

        ToggleSettingControl.onValueChanged.AddListener(isOn =>
        {
            if (isOn)
            {
                ToggleSettingMusic.isOn = false;
                MusicSetting.SetActive(false);
                ControlSetting.SetActive(true);
            }
        });
    }
    public override void HideMe(UnityAction callBack)
    {
        base.HideMe(callBack);
        Time.timeScale = 1;
    }
    public override void ShowMe()
    {
        base.ShowMe();
        MusicSlider.value = GameDataMgr.Instance.musicData.musicValue;
        SoundSlider.value = GameDataMgr.Instance.musicData.soundValue;
        MusicToggle.isOn = GameDataMgr.Instance.musicData.musicOpen;
        SoundToggle.isOn = GameDataMgr.Instance.musicData.soundOpen;
        Time.timeScale = 0;
        if (PlayerPrefs.HasKey("KeyBindings"))
        {
            GetInputAsset().LoadBindingOverridesFromJson(PlayerPrefs.GetString("KeyBindings"));
        }
        RefreshAllDisplayText();
    }
    /// <summary>
    /// 改键位的方法
    /// </summary>
    /// <param name="entry"></param>
    /// <param name="action"></param>

    private void StartRebind(KeyBindEntry entry, InputAction action)
    {
        action.Disable();
        var rebind = action.PerformInteractiveRebinding(entry.bindingIndex)
        .WithControlsExcluding("<Mouse>")
        .WithControlsExcluding("<Gamepad>");

        if (!string.IsNullOrEmpty(entry.groupName))
            rebind = rebind.WithBindingGroup(entry.groupName);  // ← 保持 Dpad 结构

        rebind.OnComplete(op =>
        {
            string rawPath = action.bindings[entry.bindingIndex].effectivePath;
            entry.keyDisplayText.text = rawPath.Replace("<Keyboard>/", "").Replace("<keyboard>/", "");
            action.Enable();
            op.Dispose();
        })
        .OnCancel(_ => action.Enable())
        .Start();


    }
    /// <summary>
    /// 重置按键
    /// </summary>
    private void RefreshAllDisplayText()
    {
        foreach (var entry in keyBindEntries)
        {
            var action = GetInputAsset().FindAction(entry.actionName);
            if (action != null)
            {
                string rawPath = action.bindings[entry.bindingIndex].effectivePath;
                entry.keyDisplayText.text = rawPath.Replace("<Keyboard>/", "").Replace("<keyboard>/", "");
            }
              
        }
    }
}
