using UnityEngine;

public class BoingSound : MonoBehaviour
{
    public AudioClip boing;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnCollisionEnter()
    {
        
        audioSource.PlayOneShot(boing);
        
    }
}
