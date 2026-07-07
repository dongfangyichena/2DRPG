using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ½±Àø¸ñ×Ó
/// </summary>
public class RewardSlot : MonoBehaviour
{
    public Image imgIcon;
    public TextMeshProUGUI txtCount;

    public void SetReward(Sprite icon, int count)
    {
        imgIcon.sprite = icon;
        txtCount.text = $"x{count}";
    }
}
