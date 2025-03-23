using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FishingArea : MonoBehaviour
{
    [SerializeField] private CameraController mainCamera;

    void OnTriggerEnter(Collider other)
    {      
        if (other.transform.CompareTag("Player")) {
            mainCamera.MoveCamera();
        }
    }

    void OnTriggerExit(Collider other)
    {      
        if (other.transform.CompareTag("Player")) {
            mainCamera.MoveCamera();
        }
    }
}
