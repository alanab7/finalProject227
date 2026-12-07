using UnityEngine;
using UnityEngine.SceneManagement;

public class Gameover : MonoBehaviour
{
    
    public Transform player;
    public GameObject ball;
    public AudioClip falling;

    
    public GameObject gameOverPanel;
    private AudioSource audioSource;

    
    public float fallThreshold = -5f;

    private bool isGameOver = false;

    void Update()
    {
        if (isGameOver || player == null)
            return;

        if (player.position.y < fallThreshold)
        {
            audioSource = GetComponent<AudioSource>();
            audioSource.PlayOneShot(falling);
            TriggerGameOver();
        }
    }

    public void TriggerGameOver()
    {
        isGameOver = true;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true); 
            ball.SetActive(false);
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

