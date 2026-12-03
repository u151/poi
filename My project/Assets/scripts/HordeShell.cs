// UnityShell側(Game.AI.Coreを参照)。Step 1では「配置して点として描画する」だけ
using UnityEngine;
using Game.AI.Core;

public class HordeShell : MonoBehaviour
{
    public Mesh mesh;            // Cube / Capsule など
    public Material material;    // GPU Instancing をON
    public int spawnCount = 500;
    public float groundY = 0.01f; // 描画時の高さ(平らなステージ前提)
    public Transform player;
    public LayerMask obstacleMask; // 壁などのレイヤー(地面は含めない)

    FlowField field;
    int lastGx = -1, lastGz = -1;

    EnemySystem enemies;
    readonly Matrix4x4[] batch = new Matrix4x4[1023];

    void Start()
    {
        var table = new[]
        {
            EnemySystem.MakeParams(speed: 3.5f, range: 1.8f, cooldown: 1.5f, damage: 1, maxHp: 3)
        };
        // 100x100マス、1マス=1m、中心が原点
        field = new FlowField(100, 100, 1f, -50f, -50f);
        for (int z = 0; z < field.H; z++)
            for (int x = 0; x < field.W; x++)
            {
                var c = new Vector3(field.OriginX + (x + 0.5f) * field.CellSize,
                                    groundY,
                                    field.OriginZ + (z + 0.5f) * field.CellSize);
                if (Physics.CheckBox(c, new Vector3(0.45f, 1f, 0.45f), Quaternion.identity, obstacleMask))
                    field.SetBlocked(x, z, true);
            }

        enemies = new EnemySystem(10000, table);

        for (int i = 0; i < spawnCount; i++)
            enemies.Spawn(Random.Range(-40f, 40f), Random.Range(-40f, 40f), 0);
    }

    void Update()
    {
        // プレイヤーが別のマスに移ったときだけ場を作り直す
        if (field.WorldToCell(player.position.x, player.position.z, out int gx, out int gz)
            && (gx != lastGx || gz != lastGz))
        {
            field.Build(gx, gz);
            lastGx = gx; lastGz = gz;
        }

        enemies.Update(Time.deltaTime, field);

        // 1023体ずつまとめて描画
        for (int i = 0; i < enemies.Count; i += 1023)
        {
            int n = Mathf.Min(1023, enemies.Count - i);
            for (int k = 0; k < n; k++)
                batch[k] = Matrix4x4.TRS(
                    new Vector3(enemies.PX[i + k], groundY, enemies.PZ[i + k]),
                    Quaternion.identity, Vector3.one * 0.8f);
            Graphics.DrawMeshInstanced(mesh, 0, material, batch, n);
        }
    }

    void OnGUI() => GUILayout.Label($"Enemies: {enemies.Count}  FPS: {1f / Time.smoothDeltaTime:0}");
}
