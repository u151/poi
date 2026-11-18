using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    public GameObject mainCamera;

    public float xspeed = 5f;
    public float jumpPower = 8f;
    public float xAdjust = 0;
    public float yAdjust = 2;
    public float zAdjust = -3;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null || rb == null) return;

        if (mainCamera != null)
        {
            mainCamera.transform.position = new Vector3(
                transform.position.x + xAdjust,
                transform.position.y + yAdjust,
                transform.position.z + zAdjust
            );
        }

        float x = 0f, z = 0f;
        if (kb.wKey.isPressed) z += 1f;
        if (kb.sKey.isPressed) z -= 1f;
        if (kb.dKey.isPressed) x += 1f;
        if (kb.aKey.isPressed) x -= 1f;

        float currentSpeed = xspeed;
        if (kb.wKey.isPressed && kb.shiftKey.isPressed)
        {
            currentSpeed *= 1.5f;
        }

        // transform.Translate を使わず、Rigidbodyの速度（linearVelocity）で動かす
        Vector3 move = new Vector3(x, 0f, z).normalized;
        rb.linearVelocity = new Vector3(move.x * currentSpeed, rb.linearVelocity.y, move.z * currentSpeed);

        // スペースキーでジャンプ
        if (kb.spaceKey.wasPressedThisFrame)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * jumpPower, ForceMode.Impulse);
        }
    }
}