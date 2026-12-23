using System.Collections;
using UnityEngine;

// 敵をウェーブ(波)で出し続ける係。シーンに1つだけ置く(空のGameObjectに付ける)。
// 流れ: 敵を決めた数だけ出す → 全部倒すまで待つ → 少し休む → 次の波(数が増える)
public class WaveSpawner : MonoBehaviour
{
    public Enemy enemyPrefab;            // 敵のプレハブ(Projectからドラッグ)
    public Transform player;             // プレイヤー(Capsule)
    public Transform[] spawnPoints;      // 敵が出る場所(空のオブジェクトを床の上に置く)
    public float spawnJitter = 2f;       // 出る場所のばらつき(m)
    public float spawnY = 0.5f;          // 出す高さ

    [Header("ウェーブ")]
    public int firstWaveCount = 5;       // 最初の波の敵の数
    public int addPerWave = 3;           // 波ごとに増える数
    public float spawnInterval = 0.3f;   // 1体出すごとの間隔(秒)
    public float waveDelay = 3f;         // 波と波の間の休み(秒)
    public int maxAlive = 100;           // 同時にいられる敵の上限

    public int wave;                     // いま何波目か
    PlayerMove playerMove;

    void Start()
    {
        Enemy.Kills = 0;
        Enemy.AliveCount = 0;
        playerMove = player.GetComponent<PlayerMove>();
        StartCoroutine(RunWaves());
    }

    IEnumerator RunWaves()
    {
        while (!playerMove.isDead)
        {
            wave++;
            int count = firstWaveCount + addPerWave * (wave - 1);

            // 1) 敵を1体ずつ出す
            for (int i = 0; i < count && !playerMove.isDead; i++)
            {
                while (Enemy.AliveCount >= maxAlive) yield return null;
                SpawnOne();
                yield return new WaitForSeconds(spawnInterval);
            }

            // 2) 全部倒すまで待つ
            while (Enemy.AliveCount > 0 && !playerMove.isDead) yield return null;

            // 3) 少し休む
            yield return new WaitForSeconds(waveDelay);
        }
    }

    void SpawnOne()
    {
        if (spawnPoints == null || spawnPoints.Length == 0) return;

        Transform sp = spawnPoints[Random.Range(0, spawnPoints.Length)];
        Vector3 pos = sp.position + new Vector3(
            Random.Range(-spawnJitter, spawnJitter), 0f, Random.Range(-spawnJitter, spawnJitter));
        pos.y = spawnY;

        Enemy e = Instantiate(enemyPrefab, pos, Quaternion.identity);
        e.player = player;
    }

    // 画面にウェーブ数と撃破数を出す
    void OnGUI()
    {
        GUI.Label(new Rect(10, 40, 300, 30), "WAVE " + wave + "   撃破: " + Enemy.Kills);
    }
}