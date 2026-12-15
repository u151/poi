using JetBrains.Annotations;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject EnemyPrefab;
    public Transform player;
    public int EnemyCount = 20;
    public Vector3 SpawnArea = new Vector3(10f, 0f, 10f);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < EnemyCount; i++)
        {
            Vector3 Enemypos = new Vector3(transform.position.x + Random.Range(-SpawnArea.x / 2, SpawnArea.x / 2),
                                                                  SpawnArea.y,
                                                                  Random.Range(-SpawnArea.z / 2, SpawnArea.z / 2));
            GameObject e = Instantiate(EnemyPrefab, Enemypos, Quaternion.identity);
            e.GetComponent<Enemy>().player = player;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
