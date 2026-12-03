// AICore側(Unity非依存)。XZ平面のグリッドで、プレイヤー方向への向きを1枚の場として持つ
namespace Game.AI.Core
{
    public sealed class FlowField
    {
        public readonly int W, H;
        public readonly float CellSize, OriginX, OriginZ;

        readonly bool[] blocked;
        readonly int[] dist, queue;
        readonly float[] dirX, dirZ;

        static readonly int[] Dx = { 1, -1, 0, 0, 1, 1, -1, -1 };
        static readonly int[] Dz = { 0, 0, 1, -1, 1, -1, 1, -1 };

        public FlowField(int w, int h, float cellSize, float originX, float originZ)
        {
            W = w; H = h; CellSize = cellSize; OriginX = originX; OriginZ = originZ;
            blocked = new bool[w * h];
            dist = new int[w * h];
            queue = new int[w * h];
            dirX = new float[w * h];
            dirZ = new float[w * h];
        }

        public void SetBlocked(int x, int z, bool b) { blocked[z * W + x] = b; }

        public bool WorldToCell(float wx, float wz, out int cx, out int cz)
        {
            cx = (int)System.Math.Floor((wx - OriginX) / CellSize);
            cz = (int)System.Math.Floor((wz - OriginZ) / CellSize);
            return cx >= 0 && cz >= 0 && cx < W && cz < H;
        }

        // ゴール(プレイヤーのマス)から幅優先探索で距離を出し、各マスの向きを決める
        public void Build(int gx, int gz)
        {
            for (int i = 0; i < dist.Length; i++) dist[i] = -1;

            int head = 0, tail = 0;
            int g = gz * W + gx;
            dist[g] = 0;
            queue[tail++] = g;

            while (head < tail)
            {
                int c = queue[head++];
                int cx = c % W, cz = c / W;
                for (int d = 0; d < 4; d++)
                {
                    int nx = cx + Dx[d], nz = cz + Dz[d];
                    if (nx < 0 || nz < 0 || nx >= W || nz >= H) continue;
                    int n = nz * W + nx;
                    if (blocked[n] || dist[n] >= 0) continue;
                    dist[n] = dist[c] + 1;
                    queue[tail++] = n;
                }
            }

            for (int i = 0; i < dist.Length; i++)
            {
                dirX[i] = 0; dirZ[i] = 0;
                if (blocked[i] || dist[i] <= 0) continue;

                int cx = i % W, cz = i / W;
                int best = dist[i], bx = 0, bz = 0;
                for (int d = 0; d < 8; d++)
                {
                    int nx = cx + Dx[d], nz = cz + Dz[d];
                    if (nx < 0 || nz < 0 || nx >= W || nz >= H) continue;
                    int n = nz * W + nx;
                    if (blocked[n] || dist[n] < 0) continue;
                    // 斜めは角を削らない
                    if (d >= 4 && (blocked[cz * W + nx] || blocked[nz * W + cx])) continue;
                    if (dist[n] < best) { best = dist[n]; bx = Dx[d]; bz = Dz[d]; }
                }
                float len = (float)System.Math.Sqrt(bx * bx + bz * bz);
                if (len > 0f) { dirX[i] = bx / len; dirZ[i] = bz / len; }
            }
        }

        public void Sample(float wx, float wz, out float dx, out float dz)
        {
            if (WorldToCell(wx, wz, out int cx, out int cz))
            {
                int i = cz * W + cx;
                dx = dirX[i]; dz = dirZ[i];
            }
            else { dx = 0f; dz = 0f; }
        }
    }
}
