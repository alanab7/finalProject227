using UnityEngine;

public class ObstacleFall : MonoBehaviour
{

   
    public Rigidbody obstacleToDrop;

    public float extraFallSpeed = 10f;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        // Trigger only once when the Player enters the field
        if (!hasTriggered && other.CompareTag("Player"))
        {
            if (obstacleToDrop != null)
            {
                hasTriggered = true;
                obstacleToDrop.isKinematic = false; // Turns on gravity so it falls
            }
        }
    }

}
