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
        var kb = Keyboard.current;
        if (kb == null || animator == null) return;

        bool running = kb.wKey.isPressed && kb.shiftKey.isPressed;
        bool walk = kb.wKey.isPressed || kb.aKey.isPressed || kb.sKey.isPressed || kb.dKey.isPressed;
        animator.SetBool("IsRunning", running);
        animator.SetBool("Running", running);
        animator.SetBool("walk", walk);
    }

    public void PlayAttack()
    {
        if (animator != null) animator.SetTrigger("Attack");
    }
}