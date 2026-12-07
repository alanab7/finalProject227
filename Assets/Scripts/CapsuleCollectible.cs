using UnityEngine;

public class CapsuleCollectible : MonoBehaviour
{
   
    public int points = 10;
    public float spinSpeed = 180f;

    public static int totalScore = 0;   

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
            Destroy(gameObject);
        }
    }
}
