using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 互动的标识
/// </summary>
public class Sign : MonoBehaviour
{
    private Animator animator;
    public bool canPress; 
    public IInteractable targetItem;

    private void Awake()
    {
        animator = this.GetComponent<Animator>();
    }
    private void Update()
    {
        this.GetComponent<SpriteRenderer>().enabled = canPress;
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Interactable"))
        {
            canPress = true;
            targetItem = other.GetComponent<IInteractable>();
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        canPress = false;
    }
    private void OnDisable()
    {
        canPress=false;
        targetItem=null;
    }
}
