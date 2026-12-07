using UnityEngine;

public class ObstacleFall : MonoBehaviour
{

   
    public Rigidbody obstacleToDrop;

    public float extraFallSpeed = 10f;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!hasTriggered && other.CompareTag("Player"))
        {
            if (obstacleToDrop != null)
            {
                hasTriggered = true;
                obstacleToDrop.isKinematic = false; 
                obstacleToDrop.AddForce(Vector3.down * extraFallSpeed, ForceMode.Impulse);
            }
        }
    }


}
