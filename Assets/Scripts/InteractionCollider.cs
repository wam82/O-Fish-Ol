using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractionCollider : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField]
    private MeshRenderer m_textInteraction;

    void Start()
    {
        var renderer = GetComponent<MeshRenderer>();
        renderer.enabled = false;
        // m_textInteraction.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {      
        if (other.transform.CompareTag("Player")) {
            m_textInteraction.enabled = true;
        }
    }

    void OnTriggerExit(Collider other)
    {      
        if (other.transform.CompareTag("Player")) {
            m_textInteraction.enabled = false;
        }
    }
}
