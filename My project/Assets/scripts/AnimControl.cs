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
        bool isRunning = Keyboard.current.wKey.isPressed;
        animator.SetBool("IsRunning", isRunning);
    }
}