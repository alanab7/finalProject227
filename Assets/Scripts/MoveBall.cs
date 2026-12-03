using UnityEngine;
using UnityEngine.InputSystem;

public class MoveBall : MonoBehaviour
{
    public float accel = 1;
    public float maxSpeed = 10;
    public float speed = 0;
    public Transform roller;
    Vector3 lastPos;

    void Start()
    {
        if (roller == null)
        {
            roller = transform;
        }

        lastPos = roller.position;
    }

    void Update()
    {
        if (Keyboard.current.upArrowKey.isPressed)
        {
            speed += accel * Time.deltaTime;
            speed = Mathf.Min(maxSpeed, speed);
        }

        if (Keyboard.current.downArrowKey.isPressed)
        {
            speed -= accel * Time.deltaTime;
            speed = Mathf.Max(-maxSpeed, speed);
        }

        transform.Translate(0, 0, speed * Time.deltaTime);

        Vector3 travel = roller.position - lastPos;
        float distance = travel.magnitude;

        if (speed < 0)
        {
            distance *= -1;
        }

        roller.Rotate(0, -distance * 360 / Mathf.PI, 0);

        lastPos = roller.position;
    }
}
