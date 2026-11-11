using UnityEngine;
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
        bool Frontwalk = Keyboard.current.wKey.isPressed;
        animator.SetBool("Frontwalk", Frontwalk);
        bool Rightwalk = Keyboard.current.dKey.isPressed;
        animator.SetBool("Rightwalk", Rightwalk);
        bool Leftwalk = Keyboard.current.aKey.isPressed;
        animator.SetBool("Leftwalk", Leftwalk);
        bool Backwalk = Keyboard.current.sKey.isPressed;
        animator.SetBool("Backwalk", Backwalk);
        bool Running = Keyboard.current.wKey.isPressed && Keyboard.current.shiftKey.isPressed;
        animator.SetBool("Running", Running);
    }
}