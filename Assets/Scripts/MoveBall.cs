using UnityEngine;
using UnityEngine.InputSystem;

public class MoveBall : MonoBehaviour
{
    public float forwardSpeed = 12f;
    public float steerSpeed = 10f;

    private Rigidbody rb;
    private float horizontal = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        horizontal = 0f;

        if (Keyboard.current == null)
            return;

        // Steer left
        if (Keyboard.current.aKey.isPressed ||
            Keyboard.current.leftArrowKey.isPressed)
        {
            horizontal = -1f;
        }

        // Steer right
        if (Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed)
        {
            horizontal = 1f;
        }

        
    }

    void FixedUpdate()
    {
        // Keep a steady forward roll along -X while letting the player steer on Z
        Vector3 targetVelocity = new Vector3(
            -forwardSpeed,
            rb.linearVelocity.y,
            horizontal * steerSpeed
        );

        // Apply velocity change smoothly without overriding vertical bounce forces
        Vector3 velocityChange = targetVelocity - rb.linearVelocity;
        velocityChange.y = 0f; // Leave vertical physics (gravity & bounce plates) untouched

        rb.AddForce(velocityChange, ForceMode.VelocityChange);
    }
}