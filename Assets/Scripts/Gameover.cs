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

        // Check if the player has fallen below the track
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
            gameOverPanel.SetActive(true); // Show the Game Over UI
        }
    }

    // Connect this function to your "Try Again" button
    public void RestartGame()
    {
        // Reloads the currently active scene from the beginning
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
