using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
/// <summary>
/// 扔出面板
/// </summary>

public class DropCountPanel : BasePanel
{
    public TextMeshProUGUI countText;
    public Slider countSlider;
    public Button btnSure;
    public Button btnCancel;
    private Action<int> onConfirm;//确认丢弃的回调函数
    public override void Init()
    {
        btnSure.onClick.AddListener(()=>
        {
            onConfirm?.Invoke((int)countSlider.value);//回调函数传出去丢弃的数量
            UIManager.Instance.HidePanel<DropCountPanel>();
        });
        btnCancel.onClick.AddListener(() =>
        {
            UIManager.Instance.HidePanel<DropCountPanel>();
        });
        countSlider.onValueChanged.AddListener((v)=>
        {
            countText.text = ((int)v).ToString();
        });
    }
    /// <summary>
    /// 打开丢弃面板初始化
    /// </summary>
    public void Open(int maxCount, Action<int> onConfirmCallback)
    {
        countSlider.minValue = 1;         
        countSlider.maxValue = maxCount;   
        countSlider.value = 1;             
        countText.text = "1";
        onConfirm = onConfirmCallback;
    }
}
