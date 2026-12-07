using UnityEngine;

public class KillObstacle : MonoBehaviour
{
    public Gameover gameOver;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            gameOver.TriggerGameOver();
        }
    }
}