using UnityEngine;

public class FlowGrid : MonoBehaviour
{
    public int gridSize = 100;
    public float cellSize = 1;
    public LayerMask obstacleMask;
    public float groundY = 0.01f;
    bool[] blocked;
    float origin;
    int[] dist;
    int[] queue;
    int[] dx = { 1, -1, 0, 0 };
    int[] dz = { 0, 0, 1, -1 };
    float[] dirX;
    float[] dirZ;
    int[] dx8 = {1,-1,0,0,1,1,-1,-1};
    int[] dz8 = {0,0,1,-1,1,-1,1,-1};
    public Transform player;
    int lastGx = -1;
    int lastGz = -1;
    
   

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dist = new int[gridSize * gridSize];
        queue = new int[gridSize * gridSize];
        dirX = new float[gridSize * gridSize];
        dirZ = new float[gridSize * gridSize];
        
        origin = -gridSize * cellSize / 2;
        blocked = new bool[gridSize * gridSize];
        for (int z = 0; z < gridSize; z++)
        {
            for (int x = 0; x < gridSize; x++)
            {
                Vector3 center = new Vector3(origin + (x + 0.5f) * cellSize, groundY, origin + (z + 0.5f) * cellSize);
                blocked[z * gridSize + x] = Physics.CheckBox(center, new Vector3(cellSize * 0.45f, 1f, cellSize * 0.45f), Quaternion.identity, obstacleMask);
            }
        }
    }

    bool WorldToCell(float wx, float wz, out int cx, out int cz)
    {
        cx = Mathf.FloorToInt((wx - origin) / cellSize);
        cz = Mathf.FloorToInt((wz - origin) / cellSize);
        if (cx >= 0 && cx < gridSize && cz >= 0 && cz < gridSize)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    void Build(int gx, int gz)
    { 
        for (int i = 0; i < dist.Length; i++)
        {
            dist[i] = -1;
        }
        int goal = gz * gridSize + gx;
        dist[goal] = 0;
        queue[0] = goal;
        int head = 0;
        int tail = 1;
        while (head < tail)
        {
            int c = queue[head];
            head++;
            int cx = c % gridSize;
            int cz = c / gridSize;
            for(int d= 0;d<4;d++)
            {
                int nx = cx +dx[d];
                int nz = cz+dz[d];
                if(nx<0 || nz<0||nx>=gridSize||nz>=gridSize) continue;
                    int n = nz * gridSize + nx;
                
                if(blocked[n]||dist[n] >=0) continue;
                    dist[n]=dist[c]+1;
                    queue[tail]=n;
                    tail++;
            }
        }
        for(int i=0; i<dist.Length; i++)
        {
            dirX[i] = 0;
            dirZ[i] = 0;
            if(blocked[i] == true || dist[i] <= 0){
                continue;
            }
            int cx = i % gridSize;
            int cz = i / gridSize;
            int best = dist[i];
            int bx=0;
            int bz=0;
            for(int d = 0; d< 8; d++)
            {
                int nx = cx + dx8[d];
                int nz = cz + dz8[d];
                if(nx < 0 || nz < 0 || nx >= gridSize || nz >= gridSize)
                {
                    continue;
                }
                int n = nz * gridSize + nx;
                if(dist[n] < 0)
                {
                    continue;
                }
                if(d>=4 && blocked[cz * gridSize + nx] || blocked[nz * gridSize + cx]){
                    continue;
                }
                if(dist[n] < best){
                    best = dist[n];
                    bx=dx8[d];
                    bz=dz8[d];
                }
                
            }
            if(bx != 0 || bz != 0)
            {
                float len = Mathf.Sqrt(bx*bx+bz*bz);
                dirX[i]=bx/len;
                dirZ[i]=bz/len;
            }
        }
    }
    public Vector3 GetDirection(float wx,float wz)
    {
        if(WorldToCell(wx,wz,out int cx,out int cz)){
            int i = cz * gridSize + cx;
            return new Vector3(dirX[i], 0, dirZ[i]);
        }   
        return Vector3.zero;
    }
    // Update is called once per frame
    void Update()
    {
        if(WorldToCell(player.position.x, player.position.z,out int gx, out int gz)){
            if(gx !=lastGx || gz!=lastGz){
                Build(gx,gz);
                lastGx=gx;
                lastGz=gz;
            }
        }
    }
    bool CellFree(float x, float z)
    {
       if (!WorldToCell(x, z, out int cx, out int cz)) return false;
       return !blocked[cz * gridSize + cx];
    }

    public bool IsFree(float wx, float wz, float radius)
    {
        return CellFree(wx - radius, wz - radius)
        && CellFree(wx + radius, wz - radius)
        && CellFree(wx - radius, wz + radius)
        && CellFree(wx + radius, wz + radius);
    }
}
