using UnityEngine;

public class LookAtBall : MonoBehaviour
{
    public Transform ball;

    public float height = 20f;
    public float distance = 10f;
    public float angle = 60f;
    public float direction = 90f;

    void LateUpdate()
    {
        // Determine which direction the camera faces
        Quaternion rotation = Quaternion.Euler(0, direction, 0);

        // Position the camera above and behind the ball
        Vector3 offset = rotation * new Vector3(0, height, -distance);

        transform.position = ball.position + offset;

        // Angle the camera downward
        transform.rotation = Quaternion.Euler(angle, direction, 0);
    }
}