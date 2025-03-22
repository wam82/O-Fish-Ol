using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class ShipBehaviour : MonoBehaviour
{
    private Vector3 m_initialPos;
    private float m_angle = 0;
    private float m_speed = 0.5f;
    private float m_magnitude = 0.3f;

    // Start is called before the first frame update
    void Start()
    {
        m_initialPos = gameObject.transform.position;     
    }

    // Update is called once per frame
    void Update()
    {
        m_angle += m_speed * Time.deltaTime;
        Vector3 bob = m_magnitude * Mathf.Cos(m_angle) * Vector3.up;
        gameObject.transform.position = m_initialPos + bob;
        
        
    }
}
