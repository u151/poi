using UnityEngine;

public class AnimControl : MonoBehaviour
{
    Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            animator.Play("Run_guard_AR");
            Debug.Log("Enterを押した！");
        }
    }
}