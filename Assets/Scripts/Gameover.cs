using UnityEngine;
using UnityEngine.SceneManagement;

public class Gameover : MonoBehaviour
{
    public Transform player;

    public GameObject gameOverPanel;

    public float fallThreshold = -5f;

    private bool isGameOver = false;

    void Update()
    {
        if (isGameOver || player == null)
            return;

        if (player.position.y < fallThreshold)
        {
            TriggerGameOver();
        }
    }

    public void TriggerGameOver()
    {
        isGameOver = true;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true); 
        }
        // pause game
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        // resume game before restarting
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
