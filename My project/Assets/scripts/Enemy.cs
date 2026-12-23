using UnityEngine;

public class Enemy : MonoBehaviour
{
    FlowGrid grid;
    public float stopdistance = 1.5f;
    public float ESpeed = 3f;
    public Transform player;
    public float separateRadius = 1.2f;
    public float separatePower = 8f;
    public float radius = 0.3f;

    [Header("戦闘")]
    public int hp = 3;
    public int attackDamage = 1;
    public float attackRange = 2f;
    public float attackCooldown = 1.5f;
    float nextAttackTime;
    PlayerMove playerHealth;

    [Header("エフェクト")]
    public GameObject hitEffect;
    public GameObject deathEffect;

    Renderer rend;
    Color baseColor;

    public static int AliveCount;
    public static int Kills;

    void OnEnable() { AliveCount++; }
    void OnDisable() { AliveCount--; }

    void Start()
    {
        grid = FindFirstObjectByType<FlowGrid>();
        playerHealth = player.GetComponent<PlayerMove>();
        rend = GetComponentInChildren<Renderer>();
        if (rend != null) baseColor = rend.material.color;
    }

    void Update()
    {
        if (hp <= 0) return;

        Vector3 move = Vector3.zero;
        Vector3 push = Vector3.zero;
        Vector3 target = new Vector3(player.position.x, transform.position.y, player.position.z);
        float distToPlayer = Vector3.Distance(transform.position, target);

        if (distToPlayer > stopdistance)
        {
            move = grid.GetDirection(transform.position.x, transform.position.z) * ESpeed;
        }

        // 攻撃
        if (playerHealth != null && !playerHealth.isDead
            && distToPlayer <= attackRange
            && Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackCooldown;
            playerHealth.TakeDamage(attackDamage);
        }

        // 近くの敵から離れる力
        Enemy[] others = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (Enemy other in others)
        {
            if (other == this || other == null || other.hp <= 0) continue;
            Vector3 away = transform.position - other.transform.position;
            away.y = 0;
            float d = away.magnitude;
            if (d < separateRadius && d > 0.0001f)
            {
                push += away.normalized * (1f - d / separateRadius);
            }
        }

        Vector3 velocity = move + push * separatePower;
        velocity = Vector3.ClampMagnitude(velocity, ESpeed);
        Vector3 step = velocity * Time.deltaTime;
        Vector3 pos = transform.position;
        if (grid.IsFree(pos.x + step.x, pos.z, radius)) pos.x += step.x;
        if (grid.IsFree(pos.x, pos.z + step.z, radius)) pos.z += step.z;
        transform.position = pos;

        // プレイヤーのほうを向く
        Vector3 look = player.position - transform.position;
        look.y = 0;
        if (look.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look), 10f * Time.deltaTime);
    }

    public void TakeDamage(int damage)
    {
        if (hp <= 0) return;
        hp -= damage;

        if (hitEffect != null)
            Instantiate(hitEffect, transform.position + Vector3.up * 0.5f, Quaternion.identity);

        if (rend != null)
        {
            rend.material.color = new Color(0.6f, 0f, 0f);
            Invoke("ResetColor", 0.1f);
        }

        if (hp <= 0)
        {
            Kills++;
            if (deathEffect != null)
                Instantiate(deathEffect, transform.position + Vector3.up * 0.5f, Quaternion.identity);
            Destroy(gameObject);
        }
    }

    void ResetColor()
    {
        if (rend != null) rend.material.color = baseColor;
    }
}