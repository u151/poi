// AICore側(asmdefで No Engine References をON)
namespace Game.AI.Core
{
    public enum EnemyState : byte { Chase = 0, Attack = 1 }

    // 種類ごとに共通のパラメータ表
    public struct EnemyParams
    {
        public float MoveSpeed;
        public float AttackRange;
        public float AttackRangeSq;   // 二乗を持っておく(距離比較を軽くする)
        public float AttackCooldown;
        public int AttackDamage;
        public int MaxHp;
    }

    public sealed class EnemySystem
    {
        public int Count;                 // 有効な敵の数(先頭からCountまでが有効)
        public readonly int Capacity;

        // 敵ごとに変わるデータ(SoA)
        public readonly float[] PX, PZ;       // 位置
        public readonly float[] VX, VZ;       // 速度
        public readonly int[] Hp;
        public readonly byte[] State;         // EnemyState
        public readonly float[] NextAttackTime;
        public readonly byte[] Type;          // 種類番号(Paramsの添字)

        // 種類ごとの共通データ
        public readonly EnemyParams[] Params;

        public EnemySystem(int capacity, EnemyParams[] paramsTable)
        {
            Capacity = capacity;
            PX = new float[capacity]; PZ = new float[capacity];
            VX = new float[capacity]; VZ = new float[capacity];
            Hp = new int[capacity];
            State = new byte[capacity];
            NextAttackTime = new float[capacity];
            Type = new byte[capacity];
            Params = paramsTable;
        }

        public static EnemyParams MakeParams(float speed, float range, float cooldown, int damage, int maxHp)
        {
            return new EnemyParams
            {
                MoveSpeed = speed,
                AttackRange = range,
                AttackRangeSq = range * range,
                AttackCooldown = cooldown,
                AttackDamage = damage,
                MaxHp = maxHp
            };
        }

        // Step 2: Chaseだけ。Flow Fieldの向きに進む
        public void Update(float dt, FlowField field)
        {
            for (int i = 0; i < Count; i++)
            {
                field.Sample(PX[i], PZ[i], out float dx, out float dz);
                float speed = Params[Type[i]].MoveSpeed;
                VX[i] = dx * speed;
                VZ[i] = dz * speed;
                PX[i] += VX[i] * dt;
                PZ[i] += VZ[i] * dt;
            }
        }

        // 配列に1体追加。満杯なら-1を返す
        public int Spawn(float x, float y, byte type)
        {
            if (Count >= Capacity) return -1;
            int i = Count++;
            PX[i] = x; PZ[i] = y;
            VX[i] = 0; VZ[i] = 0;
            Hp[i] = Params[type].MaxHp;
            State[i] = (byte)EnemyState.Chase;
            NextAttackTime[i] = 0f;
            Type[i] = type;
            return i;
        }
    }
}
