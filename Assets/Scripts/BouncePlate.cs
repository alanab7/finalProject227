using UnityEngine;

public class BouncePlate : MonoBehaviour
{
    public float bounceForce = 0.5f;

    private void OnCollisionEnter(Collision collision)
    {
        // Check if the colliding object is the player
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();

            if (rb != null)
            {
                // Reset vertical velocity so falling speed doesn't cancel out the bounce
                Vector3 currentVelocity = rb.linearVelocity;
                currentVelocity.y = 0f;
                rb.linearVelocity = currentVelocity;

                // Launch the player upward relative to the plate's orientation
                rb.AddForce(transform.up * bounceForce, ForceMode.VelocityChange);
            }
        }
    }
}
