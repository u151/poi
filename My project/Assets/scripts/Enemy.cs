using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

// Step 1: 敵が、プレイヤーに向かってまっすぐ歩く
public class EnemyHorde : MonoBehaviour
{
    public float stopdistance = 1.5f;
    public float ESpeed = 3f;
    public Transform player;

    void Start()
    {
       
    }

   

    void Update()
    {

        Vector3 target = new Vector3(player.position.x, transform.position.y, player.position.z);
        if (Vector3.Distance(transform.position, target) > stopdistance)
        transform.position = Vector3.MoveTowards(transform.position, target, ESpeed * Time.deltaTime);
    }
}
