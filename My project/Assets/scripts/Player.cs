using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    public GameObject mainCamera;

    public float xspeed = 5f;
    public float yspeed = 5f;
    public float xAdjust = 0;
    public float yAdjust = 0;
    public float zAdjust = 0;
    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;
        mainCamera.transform.position = new Vector3(transform.position.x + xAdjust, transform.position.y + yAdjust, transform.position.z + zAdjust);
        float x = 0f, y = 0f, z = 0f;
        float sin = Mathf.Sin(y);
        if (kb.wKey.isPressed) z += 1f;
        if (kb.sKey.isPressed) z -= 1f;
        if (kb.dKey.isPressed) x += 1f;
        if (kb.aKey.isPressed) x -= 1f;
        if (kb.wKey.isPressed && kb.shiftKey.isPressed)
        {
            z += 1f;
        }
        Vector3 move = new Vector3(x, 0, z).normalized;
        transform.Translate(move * xspeed * Time.deltaTime, Space.World);
        if (kb.spaceKey.wasPressedThisFrame) 
        {
            y += 1f;
            Vector3 move2 = new Vector3(0, sin, 0).normalized;
            transform.Translate(move2 * yspeed * 1, Space.World);
        }
    }
}