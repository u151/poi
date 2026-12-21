using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerMove : MonoBehaviour
{
    public GameObject mainCamera;

    public float xspeed = 5f;
    public float jumpPower = 1f;
    public float ATK = 1;

    [Header("体力")]
    public int maxHp = 10;
    public int hp;
    public bool isDead;
    public float mouseSensitivity = 0.4f;   // マウス視点の感度
    public float xAdjust = 0;
    public float yAdjust = 2;
    public float zAdjust = -3;

    [Header("攻撃")]
    public float attackRange = 2.5f;        // 攻撃が届く距離
    public float attackAngle = 120f;        // 攻撃できる角度(正面を中心にした、扇の広さ)
    public float attackCooldown = 0.5f;     // 次に攻撃できるまでの時間(秒)
    public float attackHitDelay = 0.97f;    // クリックから、ダメージが入るまでの時間(秒)。29フレーム ÷ 30fps = 約0.97秒
    float nextAttackTime;                   // 次に攻撃できる時刻

    private Rigidbody rb;
    private AnimControl animControl;            // アニメーションを動かす係

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        hp = maxHp;
        animControl = GetComponentInChildren<AnimControl>();   // 自分か、子オブジェクトから探す
    }

    void Update()
    {
        var kb = Keyboard.current;
        var mouse = Mouse.current;
        if (kb == null || rb == null) return;

        // 死んでいたら、操作を受け付けず、横の動きを止める
        if (isDead)
        {
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
            // Rキーで、最初からやり直す(シーンを読み込み直す)
            if (kb.rKey.wasPressedThisFrame)
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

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

        // 左クリックで攻撃(押した瞬間だけ。クールダウン中は出せない)
        if (mouse != null && mouse.leftButton.wasPressedThisFrame && Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackCooldown;
            if (animControl != null) animControl.PlayAttack();   // 攻撃が成立したときだけ、アニメーションを再生
            StartCoroutine(AttackAfterDelay());                  // ダメージは、少し待ってから入れる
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

    // 指定した時間だけ待ってから、攻撃の判定をする(アニメーションの振り下ろしに合わせる)
    IEnumerator AttackAfterDelay()
    {
        yield return new WaitForSeconds(attackHitDelay);
        if (!isDead) Attack();
    }

    // 敵が、攻撃のときに呼ぶ
    public void TakeDamage(int damage)
    {
        if (isDead) return;          // もう死んでいたら、何もしない
        hp -= damage;
        if (hp <= 0)
        {
            hp = 0;
            isDead = true;
            Debug.Log("GAME OVER");
        }
    }

    // 画面の左上にHPを表示する(簡易表示)
    void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 300, 30), "HP: " + hp + " / " + maxHp);
        if (isDead)
        {
            GUI.Label(new Rect(Screen.width / 2 - 100, Screen.height / 2, 300, 30), "GAME OVER   (Rキーでリスタート)");
        }
    }

    // 正面の扇形の範囲にいる敵に、ダメージを与える
    void Attack()
    {
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (Enemy e in enemies)
        {
            Vector3 toEnemy = e.transform.position - transform.position;
            toEnemy.y = 0;                                              // 高さの差は無視する

            if (toEnemy.magnitude > attackRange) continue;              // 遠すぎる敵は、飛ばす
            if (Vector3.Angle(transform.forward, toEnemy) > attackAngle / 2f) continue;   // 正面の扇の外は、飛ばす

            e.TakeDamage(Mathf.RoundToInt(ATK));
        }
    }

    // プレイヤーを選んだとき、攻撃の範囲を、シーンビューに黄色い線で表示する
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        Vector3 left = Quaternion.Euler(0, -attackAngle / 2f, 0) * transform.forward * attackRange;
        Vector3 right = Quaternion.Euler(0, attackAngle / 2f, 0) * transform.forward * attackRange;
        Gizmos.DrawLine(transform.position, transform.position + left);
        Gizmos.DrawLine(transform.position, transform.position + right);
    }
}
