using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarTrafficLightRed : MonoBehaviour
{
    [SerializeField] private Material[] trafficMaterials; 
    // 0 = Green, 1 = Yellow, 2 = Red
    private Renderer rendererMat;

    [SerializeField] private float redTime = 10f;
    [SerializeField] private float greenTime = 10f;

    [SerializeField] private Collider trafficBarrier; // assign in Inspector

    private void Start() 
    {
        rendererMat = GetComponent<Renderer>();
        rendererMat.enabled = true;
        StartCoroutine(SwitchLights());
    }

    IEnumerator SwitchLights()
    {
        while (true)
        {
            // GREEN
            rendererMat.sharedMaterial = trafficMaterials[0];
            trafficBarrier.enabled = false; // cars can pass
            yield return new WaitForSeconds(greenTime);

            // YELLOW
            rendererMat.sharedMaterial = trafficMaterials[1];
            yield return new WaitForSeconds(2);

            // RED
            rendererMat.sharedMaterial = trafficMaterials[2];
            trafficBarrier.enabled = true; // cars must stop
            yield return new WaitForSeconds(redTime);

            // YELLOW again before green
            rendererMat.sharedMaterial = trafficMaterials[1];
            yield return new WaitForSeconds(2);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (trafficBarrier.enabled && other.CompareTag("Car"))
        {
            Debug.Log("Car stopped at red light: " + other.name);
            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.velocity = Vector3.zero; // freeze car
            }
        }
    }
}