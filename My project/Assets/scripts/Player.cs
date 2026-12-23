using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerMove : MonoBehaviour
{
    public GameObject mainCamera;

    public float xspeed = 5f;
    public float jumpPower = 1f;
    public float mouseSensitivity = 0.4f;
    public float xAdjust = 0;
    public float yAdjust = 2;
    public float zAdjust = -3;

    [Header("HP")]
    public int maxHp = 10;
    public int hp;
    public bool isDead;

    [Header("攻撃")]
    public float ATK = 1;
    public float attackRange = 2.5f;
    public float attackAngle = 120f;
    public float attackCooldown = 1.0f;
    public float attackHitDelay = 0.97f;
    float nextAttackTime;

    Rigidbody rb;
    AnimControl anim;
    float flashAlpha;
    Texture2D flashTex;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponent<AnimControl>();
        hp = maxHp;

        flashTex = new Texture2D(1, 1);
        flashTex.SetPixel(0, 0, Color.white);
        flashTex.Apply();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        flashAlpha = Mathf.MoveTowards(flashAlpha, 0f, Time.deltaTime * 1.5f);

        var kb = Keyboard.current;
        var mouse = Mouse.current;
        if (kb == null || rb == null) return;

        if (kb.escapeKey.wasPressedThisFrame)
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        if (isDead)
        {
            rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
            if (kb.rKey.wasPressedThisFrame)
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        // 視点
        if (mouse != null)
        {
            float mx = mouse.delta.ReadValue().x * mouseSensitivity;
            if (Mathf.Abs(mx) > 0.001f)
                transform.Rotate(0f, mx, 0f, Space.World);
        }

        // カメラ追従
        if (mainCamera != null)
        {
            Vector3 offset = new Vector3(xAdjust, yAdjust, zAdjust);
            mainCamera.transform.position = transform.position + transform.rotation * offset;
            mainCamera.transform.rotation = transform.rotation;
        }

        // 移動
        float x = 0f, z = 0f;
        if (kb.wKey.isPressed) z += 1f;
        if (kb.sKey.isPressed) z -= 1f;
        if (kb.dKey.isPressed) x += 1f;
        if (kb.aKey.isPressed) x -= 1f;

        float currentSpeed = xspeed;
        if (kb.wKey.isPressed && kb.shiftKey.isPressed) currentSpeed *= 1.5f;

        Vector3 move = (transform.right * x + transform.forward * z).normalized;
        rb.linearVelocity = new Vector3(move.x * currentSpeed, rb.linearVelocity.y, move.z * currentSpeed);

        if (kb.spaceKey.wasPressedThisFrame)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * jumpPower, ForceMode.Impulse);
        }

        // 攻撃(クールダウン中は出ない)
        if (mouse != null && mouse.leftButton.wasPressedThisFrame && Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackCooldown;
            if (anim != null) anim.PlayAttack();
            Invoke("Attack", attackHitDelay);
        }
    }

    void Attack()
    {
        if (isDead) return;
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (Enemy e in enemies)
        {
            if (e == null || e.hp <= 0) continue;
            Vector3 to = e.transform.position - transform.position;
            to.y = 0;
            if (to.magnitude > attackRange) continue;
            if (Vector3.Angle(transform.forward, to) > attackAngle * 0.5f) continue;
            e.TakeDamage(Mathf.RoundToInt(ATK));
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;
        hp -= damage;
        flashAlpha = 0.4f;
        if (hp <= 0)
        {
            hp = 0;
            isDead = true;
        }
    }

    void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 300, 30), "HP: " + hp + " / " + maxHp);
        if (isDead)
            GUI.Label(new Rect(Screen.width / 2 - 120, Screen.height / 2 - 20, 300, 40), "GAME OVER  (Rでリスタート)");

        GUI.color = new Color(0.6f, 0f, 0f, flashAlpha);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), flashTex);
        GUI.color = Color.white;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}