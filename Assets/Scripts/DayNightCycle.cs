using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class DayNightCycle : MonoBehaviour
{
    private Light m_light;
    private float m_omega = 360f / (0.5f * 60f); 

    public Color m_dayColor = new Color(1f, 0.95f, 0.84f);
    public Color m_nightColor = new Color(0.2f, 0.2f, 0.5f);
    public float m_dayIntensity = 1f;
    public float m_nightIntensity = 0.2f;

    // Start is called before the first frame update
    void Start()
    {
        m_light = GetComponent<Light>();
    }

    // Update is called once per frame
    void Update()
    {
        float normalizedTime = Mathf.PingPong(2 * transform.rotation.eulerAngles.y / 360f , 1f); 
        m_light.color = Color.Lerp(m_dayColor, m_nightColor, normalizedTime);
        m_light.intensity = Mathf.Lerp(m_dayIntensity, m_nightIntensity, normalizedTime);

        Vector3 currentRotation = transform.rotation.eulerAngles;
        float newAngleX = currentRotation.x + m_omega * Time.deltaTime;
        float newAngleY = currentRotation.y + m_omega * Time.deltaTime;
        transform.rotation = Quaternion.Euler(newAngleX, newAngleY, currentRotation.z);    
        }
}
