using UnityEngine;

public class carmove : MonoBehaviour
{
    public float speed = 10f;        // Forward/backward speed
    public float turnSpeed = 100f;   // Rotation speed

    void Update()
    {
        // Get input from arrow keys
        float move = Input.GetAxis("Vertical");   // Up/Down arrows
        float turn = Input.GetAxis("Horizontal"); // Left/Right arrows

        // Move the car forward/backward
        transform.Translate(Vector3.forward * move * speed * Time.deltaTime);

        // Rotate the car left/right
        transform.Rotate(Vector3.up * turn * turnSpeed * Time.deltaTime);
    }
}