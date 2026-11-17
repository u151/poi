
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    public GameObject mainCamera;

    public float xspeed = 5f;
    public float yspeed = 50f;
    public float xAdjust = 0;
    public float yAdjust = 0;
    public float zAdjust = 0;

    private float jumpAngle = 0f;   // Sinに入れる角度（0 ～ π）
    private bool isJumping = false; // ジャンプ中かどうか

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }
    void Update()
    {

        var kb = Keyboard.current;
        if (kb == null) return;

        mainCamera.transform.position = new Vector3(
            transform.position.x + xAdjust,
            transform.position.y + yAdjust,
            transform.position.z + zAdjust
        );

        float x = 0f, z = 0f;
        if (kb.wKey.isPressed) z += 1f;
        if (kb.sKey.isPressed) z -= 1f;
        if (kb.dKey.isPressed) x += 1f;
        if (kb.aKey.isPressed) x -= 1f;
        if (kb.wKey.isPressed && kb.shiftKey.isPressed)
        {
            z += 1f;
        }

        Vector3 move = new Vector3(x, 0, z).normalized;
        transform.Translate(move * xspeed * Time.deltaTime, Space.World);

        // スペースキーを押した瞬間にジャンプ開始
        if (kb.spaceKey.wasPressedThisFrame && !isJumping)
        {
            isJumping = true;
            jumpAngle = 0f;
        }

        // ジャンプ中の処理
        if (isJumping)
        {
            // 角度を少しずつ増やす（π = 約3.14 まで）
            jumpAngle += Time.deltaTime * 5f;

            if (jumpAngle >= Mathf.PI)
            {
                // 角度が180度（π）を超えたらジャンプ終了
                isJumping = false;
            }
            else
            {
                // Cos（Sinの変化量）を使って上下に滑らかに動かす
                float yMove = Mathf.Cos(jumpAngle) * yspeed;
                transform.Translate(new Vector3(0, yMove, 0) * Time.deltaTime, Space.World);
            }
        }
    }
}
