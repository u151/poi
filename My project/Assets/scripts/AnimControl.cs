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

        // 攻撃アニメーションは、ここではクリックを見ない。
        // PlayerMove が「攻撃が成立した」ときに、PlayAttack() を呼ぶ。
    }

    // PlayerMove から呼ぶ(クールダウンが終わっているときだけ呼ばれる)
    public void PlayAttack()
    {
        animator.SetTrigger("Attack");
    }
}
