using UnityEngine;

// Step 1: 敵が、プレイヤーに向かってまっすぐ歩く
public class EnemyHorde : MonoBehaviour
{
    public GameObject enemyPrefab;   // 敵にするもの(Cubeなど)
    public Transform player;         // 追いかける相手
    public int count = 20;           // 敵の数
    public float speed = 3f;         // 歩く速さ
    public Vector2 areaSize = new Vector2(40f, 40f);   // 敵が出る範囲の大きさ(横, 奥行き)

    GameObject[] enemies;            // 敵を入れておく箱

    void Start()
    {
        enemies = new GameObject[count];
        for (int i = 0; i < count; i++)
        {
            // このオブジェクトを中心にした四角の中の、ランダムな場所に出す
            Vector3 center = transform.position;
            Vector3 pos = new Vector3(
                center.x + Random.Range(-areaSize.x / 2f, areaSize.x / 2f),
                1.0f,
                center.z + Random.Range(-areaSize.y / 2f, areaSize.y / 2f));
            enemies[i] = Instantiate(enemyPrefab, pos, Quaternion.identity);
        }
    }

    // シーンビューに、敵が出る範囲を緑の枠で表示する(ゲーム中には出ない)
    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, new Vector3(areaSize.x, 0.1f, areaSize.y));
    }

    void Update()
    {
        // 全員を、プレイヤーのほうへ少しずつ動かす
        for (int i = 0; i < count; i++)
        {
            Vector3 target = new Vector3(player.position.x, 0.5f, player.position.z);
            enemies[i].transform.position =
                Vector3.MoveTowards(enemies[i].transform.position, target, speed * Time.deltaTime);
        }
    }
}
