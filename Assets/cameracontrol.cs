using UnityEngine;

public class cameracontrol : MonoBehaviour
{
    [Header("Target to follow")]
    public Transform target;   // Assign your car here

    [Header("Camera settings")]
    public Vector3 offset = new Vector3(0f, 5f, -10f); // Position offset
    public float followSpeed = 5f;                     // Smoothness of movement
    public float rotationSpeed = 3f;                   // Smoothness of rotation

    void LateUpdate()
    {
        if (target == null) return;

        // Desired position
        Vector3 desiredPosition = target.position + target.TransformDirection(offset);

        // Smoothly move camera
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);

        // Smoothly rotate camera to look at target
        Quaternion desiredRotation = Quaternion.LookRotation(target.position - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, rotationSpeed * Time.deltaTime);
    }
}