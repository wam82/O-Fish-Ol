using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FishingTransition : MonoBehaviour
{
    [SerializeField]
    private CameraController m_cam;

    // Start is called before the first frame update
    void Start()
    {
        var renderer = GetComponent<MeshRenderer>();
        renderer.enabled = false;
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

        void OnTriggerEnter(Collider other)
    {      
        if (other.transform.CompareTag("Player")) {
            GameLogic.Instance.AllowFishing();
            m_cam.MoveCamera();
        }
    }

    void OnTriggerExit(Collider other)
    {      
        if (other.transform.CompareTag("Player")) {
            GameLogic.Instance.DisallowFishing();
            m_cam.MoveCamera();
        }
    }
}
