using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class RodShopPopper : MonoBehaviour
{

    [SerializeField] 
    private UIDocument m_storePage;

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player")) {
            m_storePage.gameObject.SetActive(true);
            other.GetComponent<PlayerInput>().actions.FindActionMap("Boat").Disable();
            other.GetComponent<PlayerInput>().enabled = false;
        }      
    }
    // void OnTriggerExit(Collider other)
    // {
    //     if (other.gameObject.CompareTag("Player")) {
    //         m_storePage.gameObject.SetActive(false);
    //     }   
    // }
}
