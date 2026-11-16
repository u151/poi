using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AdaptivePerformance.Provider;
using UnityEngine.InputSystem;

public class AnimControl : MonoBehaviour
{
    Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {        
        bool isRunning = Keyboard.current.wKey.isPressed && Keyboard.current.shiftKey.isPressed;
        animator.SetBool("IsRunning", isRunning);
        bool walk = Keyboard.current.wKey.isPressed || Keyboard.current.dKey.isPressed || Keyboard.current.aKey.isPressed || Keyboard.current.sKey.isPressed;
        animator.SetBool("walk", walk);
        //bool Rightwalk = Keyboard.current.dKey.isPressed;
        //animator.SetBool("Rightwalk", Rightwalk);
        //bool Leftwalk = Keyboard.current.aKey.isPressed;
        //animator.SetBool("Leftwalk", Leftwalk);
        //bool Backwalk = Keyboard.current.sKey.isPressed;
        //animator.SetBool("Backwalk", Backwalk);
        bool Running = Keyboard.current.wKey.isPressed && Keyboard.current.shiftKey.isPressed;
        animator.SetBool("Running", Running);
        if(Mouse.current.leftButton.wasPressedThisFrame)
        animator.SetTrigger("Attack");
        

       
    }
}