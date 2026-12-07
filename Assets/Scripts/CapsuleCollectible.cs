using UnityEngine;

public class CapsuleCollectible : MonoBehaviour
{
   
    public int points = 10;
    public float spinSpeed = 180f;

    public static int totalScore = 0;  
    public Transform gem;

    public  AudioClip chaching;

    void Update()
    {
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            totalScore += points;
            Debug.Log("Score: " + totalScore);
            AudioSource.PlayClipAtPoint(chaching, Camera.main.transform.position);
            Destroy(gameObject);
        }
    }
}
