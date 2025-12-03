using UnityEngine;

public class Spining : MonoBehaviour
{

    public float roationSpeed = 50f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        transform.Rotate(Vector3.forward * roationSpeed * Time.deltaTime);

    }
}
