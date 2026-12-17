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
    public Transform player;
    int lastGx = -1;
    int lastGz = -1;
    
   

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dist = new int[gridSize * gridSize];
        queue = new int[gridSize * gridSize];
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

        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
