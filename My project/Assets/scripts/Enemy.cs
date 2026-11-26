using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    protected enum State { Patrol, Chase, Attack }

    [Header("ステータス")]
    public Transform player;
    public int hp = 3;
    public int attackDamage = 1;
    public float moveSpeed = 3.5f;

    [Header("AI設定")]
    public float sightRange = 12f;
    public float sightAngle = 120f;
    public float attackRange = 1.8f;
    public float loseRange = 18f;
    public float patrolRadius = 8f;
    public float attackCooldown = 1.5f;
    public LayerMask obstacleMask;

    protected NavMeshAgent agent;
    protected State state = State.Patrol;
    protected Vector3 spawnPos;
    protected float nextAttackTime;

    protected virtual void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = moveSpeed;
        spawnPos = transform.position;

        if (player == null)
            player = GameObject.FindWithTag("Player").transform;

        SetRandomPatrolPoint();
    }

    protected virtual void Update()
    {
        float dist = Vector3.Distance(transform.position, player.position);

        switch (state)
        {
            case State.Patrol:
                agent.stoppingDistance = 0f;
                if (!agent.pathPending && agent.remainingDistance < 0.5f)
                    SetRandomPatrolPoint();
                if (CanSeePlayer(dist)) state = State.Chase;
                break;

            case State.Chase:
                agent.stoppingDistance = attackRange * 0.8f;
                agent.SetDestination(player.position);
                if (dist <= attackRange) state = State.Attack;
                else if (dist > loseRange) state = State.Patrol;
                break;

            case State.Attack:
                agent.SetDestination(transform.position);
                FacePlayer();
                if (Time.time >= nextAttackTime)
                {
                    nextAttackTime = Time.time + attackCooldown;
                    Attack();
                }
                if (dist > attackRange * 1.2f) state = State.Chase;
                break;
        }
    }

    // 子クラスで上書きする：攻撃の中身
    protected virtual void Attack()
    {
        Debug.Log($"{name} の近接攻撃！ ダメージ {attackDamage}");
        // ここにプレイヤーのHPを減らす処理
    }

    // 子クラスで上書きする：被ダメージ
    public virtual void TakeDamage(int damage)
    {
        hp -= damage;
        state = State.Chase;
        if (hp <= 0) Die();
    }

    // 子クラスで上書きする：死亡時の処理
    protected virtual void Die()
    {
        Destroy(gameObject);
    }

    protected bool CanSeePlayer(float dist)
    {
        if (dist > sightRange) return false;

        Vector3 dir = (player.position - transform.position).normalized;
        if (Vector3.Angle(transform.forward, dir) > sightAngle * 0.5f) return false;

        Vector3 eye = transform.position + Vector3.up * 1f;
        if (Physics.Raycast(eye, dir, dist, obstacleMask)) return false;

        return true;
    }

    protected void FacePlayer()
    {
        Vector3 dir = player.position - transform.position;
        dir.y = 0;
        if (dir.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(
                transform.rotation, Quaternion.LookRotation(dir), 10f * Time.deltaTime);
    }

    protected void SetRandomPatrolPoint()
    {
        Vector3 random = spawnPos + Random.insideUnitSphere * patrolRadius;
        if (NavMesh.SamplePosition(random, out NavMeshHit hit, patrolRadius, NavMesh.AllAreas))
            agent.SetDestination(hit.position);
    }
}