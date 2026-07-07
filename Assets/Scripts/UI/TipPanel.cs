using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TipPanel : BasePanel
{
    public TextMeshProUGUI tip;
    public Button btnQuit;
    public override void Init()
    {
        btnQuit.onClick.AddListener(()=>
        {
            UIManager.Instance.HidePanel<TipPanel>();
        });
    }
    public void ChangeInfo(string info)
    {
        tip.text = info;
    }
}
