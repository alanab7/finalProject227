using UnityEngine;

public class LookAtBall : MonoBehaviour
{
    public Transform ball;
    // Update is called once per frame
    void Update()
    {
        transform.LookAt(ball);
    }
}
