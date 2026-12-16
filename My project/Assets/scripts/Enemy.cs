using UnityEngine;

// Step 1: 敵が、プレイヤーに向かってまっすぐ歩く
public class Enemy : MonoBehaviour
{
    public float stopdistance = 1.5f;
    public float ESpeed = 3f;
    public Transform player;
    public float separateRadius = 1.2f;
    public float separatePower = 8f;

    void Start()
    {
       
    }

   

    void Update()
    {
        Vector3 move = new Vector3(0, 0, 0);
        Vector3 push = new Vector3(0, 0, 0);
        Vector3 velocity = new Vector3(0, 0, 0);
        Vector3 target = new Vector3(player.position.x, transform.position.y, player.position.z);
        if (Vector3.Distance(transform.position, target) > stopdistance)
        {
            move = (target - transform.position).normalized * ESpeed;
            //transform.position = Vector3.MoveTowards(transform.position, target, ESpeed * Time.deltaTime);
        }
        Enemy[] others = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (Enemy other in others)
        {
            if(other == this){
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
        transform.position += velocity * Time.deltaTime;
        

    }
}
