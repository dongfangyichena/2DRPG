using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 传送门到下一关
/// </summary>
public class Portal : MonoBehaviour, IInteractable
{
    public string targetSceneName;
    public string targetPortalName;
    private bool isTriggered;

    public void TriggerAction()
    {
        if (isTriggered) return;
        isTriggered = true;

        SceneLoader.Instance.LoadScene(targetSceneName, targetPortalName);
    }
}
