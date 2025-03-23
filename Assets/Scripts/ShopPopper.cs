using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class RodShopPopper : MonoBehaviour
{

    [SerializeField] 
    private UIDocument m_storePage;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player")) {
            m_storePage.gameObject.SetActive(true);
        }      
    }
    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player")) {
            m_storePage.gameObject.SetActive(false);
        }   
    }
}
