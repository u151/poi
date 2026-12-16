using UnityEngine;

public class FlowGrid : MonoBehaviour
{
    public int gridSize = 100;
    public float cellSize = 1;
    public LayerMask obstacleMask;
    public float groundY = 0.01f;
    bool[] blocked;
    float origin;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        origin = -gridSize * cellSize / 2;
        blocked = new bool[gridSize * gridSize];
        for()
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
