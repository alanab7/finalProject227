using UnityEngine;
using UnityEngine.InputSystem;

public class MoveBall : MonoBehaviour
{
    public float speed = 5f;

    private Rigidbody rb;
    private float horizontal = 0;
    private float vertical = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        horizontal = 0;
        vertical = 0;

        if (Keyboard.current == null)
            return;

        // Move left
        if (Keyboard.current.aKey.isPressed ||
            Keyboard.current.leftArrowKey.isPressed)
        {
            horizontal = -1;
        }

        // Move right
        if (Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed)
        {
            horizontal = 1;
        }

        // Move forward
        if (Keyboard.current.wKey.isPressed ||
            Keyboard.current.upArrowKey.isPressed)
        {
            vertical = 1;
        }

        // Move backward
        if (Keyboard.current.sKey.isPressed ||
            Keyboard.current.downArrowKey.isPressed)
        {
            vertical = -1;
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(
            -vertical * speed,
            rb.linearVelocity.y,
            horizontal * speed
        );
    }
}