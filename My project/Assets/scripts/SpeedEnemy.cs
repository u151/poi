using UnityEngine;

public class SpeedEnemy : Enemy
{
    protected override void Start()
    {
        moveSpeed *= 2.0f; // スピードを2倍にする
        base.Start();
        
    }
}