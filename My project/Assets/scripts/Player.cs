using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    public GameObject mainCamera;

    public float xspeed = 5f;
    public float jumpPower = 1f;
    public float ATK = 1;
    public float mouseSensitivity = 0.4f;   // マウス視点の感度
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
        var mouse = Mouse.current;
        if (kb == null || rb == null) return;

        // マウスで左右視点移動(プレイヤーをY軸回転)
        if (mouse != null)
        {
            float mx = mouse.delta.ReadValue().x * mouseSensitivity;
            if (Mathf.Abs(mx) > 0.001f)
            {
                transform.Rotate(0f, mx, 0f, Space.World);
            }
        }

        // カメラはプレイヤーの向きに合わせて後ろに追従
        if (mainCamera != null)
        {
            Vector3 offset = new Vector3(xAdjust, yAdjust, zAdjust);
            mainCamera.transform.position = transform.position + transform.rotation * offset;
            mainCamera.transform.rotation = transform.rotation;
        }

        // 前後左右の入力(WASD)
        float x = 0f, z = 0f;
        if (kb.wKey.isPressed) z += 1f;
        if (kb.sKey.isPressed) z -= 1f;
        if (kb.dKey.isPressed) x += 1f;
        if (kb.aKey.isPressed) x -= 1f;
        if (mouse.leftButton.isPressed)
        {

        }

        // Shift + W でダッシュ
        float currentSpeed = xspeed;
        if (kb.wKey.isPressed && kb.shiftKey.isPressed)
        {
            currentSpeed *= 1.5f;
        }

        // プレイヤーの向き基準で移動し、Rigidbodyの速度で動かす
        Vector3 move = (transform.right * x + transform.forward * z).normalized;
        rb.linearVelocity = new Vector3(move.x * currentSpeed, rb.linearVelocity.y, move.z * currentSpeed);

        // スペースキーでジャンプ
        if (kb.spaceKey.wasPressedThisFrame)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * jumpPower, ForceMode.Impulse);
        }
    }
}
