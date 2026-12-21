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
    public float attackRange = 2f;       // この距離以内なら、攻撃する(stopdistanceより少し大きく)
    public float attackCooldown = 1.5f;  // 次に攻撃できるまでの時間(秒)
    float nextAttackTime;                // 次に攻撃できる時刻
    PlayerMove playerHealth;              // プレイヤーのスクリプト(HPを持っている)

    void Start()
    {
        grid = FindFirstObjectByType<FlowGrid>();
        playerHealth = player.GetComponent<PlayerMove>();   // プレイヤーのスクリプトを取り出す
    }

    void Update()
    {
        Vector3 move = new Vector3(0, 0, 0);
        Vector3 push = new Vector3(0, 0, 0);
        Vector3 velocity = new Vector3(0, 0, 0);
        Vector3 target = new Vector3(player.position.x, transform.position.y, player.position.z);
        if (Vector3.Distance(transform.position, target) > stopdistance)
        {
            move = grid.GetDirection(transform.position.x, transform.position.z) * ESpeed;
        }

        // 攻撃: 範囲内にいて、クールダウンが終わっていたら、ダメージを与える
        if (playerHealth != null
            && Vector3.Distance(transform.position, target) <= attackRange
            && Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackCooldown;
            playerHealth.TakeDamage(attackDamage);
        }

        // 近くの敵から離れる力(全員を調べる)
        Enemy[] others = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (Enemy other in others)
        {
            if (other == this)
            {
                continue;
            }
            Vector3 away = transform.position - other.transform.position;
            away.y = 0;
            float d = away.magnitude;
            if (d < separateRadius && d > 0.0001f)
            {
                push += away.normalized * (1f - d / separateRadius);
            }
        }

        velocity = move + push * separatePower;
        velocity = Vector3.ClampMagnitude(velocity, ESpeed);
        Vector3 step = velocity * Time.deltaTime;
        Vector3 pos = transform.position;
        if (grid.IsFree(pos.x + step.x, pos.z, radius)) pos.x += step.x;
        if (grid.IsFree(pos.x, pos.z + step.z, radius)) pos.z += step.z;
        transform.position = pos;
    }

    // プレイヤーの攻撃が、呼ぶ(明日つなぐ)
    public void TakeDamage(int damage)
    {
        hp -= damage;
        if (hp <= 0) Destroy(gameObject);
    }
}
