using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaterBehaviour : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Bait")) {
            Debug.Log("test");
            //collision.gameObject.GetComponent<Rigidbody>().isKinematic = true;
            collision.gameObject.GetComponent<Rigidbody>().velocity = Vector3.zero;
            GameLogic.Instance.RegisterBait(collision.gameObject);
            GameLogic.Instance.InitiateFishingLoop();
        }      
    }
}
