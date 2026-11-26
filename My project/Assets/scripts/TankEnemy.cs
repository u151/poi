using UnityEngine;

public class TankEnemy : Enemy
{
    protected override void Start()
    {
        moveSpeed *= 0.5f; // スピードを半分にする
        hp *= 2; // HPを2倍にする
        base.Start();

    }
}

