using UnityEngine;

public class Spinner : MonoBehaviour
{
    
    public Transform spinner;
    public float rotateSpeed = 3f;
    // Update is called once per frame
    void Update()
    {
        spinner.transform.RotateAround(spinner.position, Vector3.up, rotateSpeed * Time.deltaTime);
    }
}
