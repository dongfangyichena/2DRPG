using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// NPC按E打开商店
/// </summary>
public class ShopNPC : MonoBehaviour,IInteractable
{
    public ShopDataSO shopData;

    public void TriggerAction()
    {
        if(shopData==null)
            return;
        ShopPanel panel = UIManager.Instance.ShowPanel<ShopPanel>();
        panel.OpenShop(shopData);
    }
}
