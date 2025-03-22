using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
     [Header("Day-Night Cycle Settings")]
    public float cycleDuration = 0.5f * 60f; 
    private float omega;
    private float timeProgress;

    [Header("Lighting Settings")]
    public Color dayColor = new Color(1f, 0.95f, 0.84f);
    public Color nightColor = new Color(0.2f, 0.2f, 0.5f);
    public float dayIntensity = 1f;
    public float nightIntensity = 0.2f;
    public float sunAngle = 30f;

    [Header("Lights")]
    public Light sunLight;
    public Light moonLight;

    [Header("Wave param")]
    public float k = 10f;
    public float a = 0f;
    public float pulseFrequency = 1f;

    private float timer = 0;

    void Start() {
        omega = 360f / cycleDuration; 
        if (sunLight == null)
        {
            sunLight = GetComponent<Light>();
        }

        if (moonLight == null)
        {
            
            moonLight = new GameObject("Moon Light").AddComponent<Light>();
            moonLight.type = LightType.Directional;
            moonLight.color = new Color(0.5f, 0.5f, 1f);
            moonLight.intensity = 0.1f;
            moonLight.enabled = false;
        }
    }

    void Update() {
        timeProgress += Time.deltaTime / cycleDuration; 

        if (timeProgress >= 1f)
        {
            timeProgress -= 1f;
        }

        float sineWave = Mathf.Sin(timeProgress * Mathf.PI * 2f * pulseFrequency);
        float smoothPulse = 2f / (1f + Mathf.Exp(-k * (sineWave - a))) - 1f;
        float normalizedValue = (smoothPulse + 1f) / 2f;

        float rotationAngle = timeProgress * 360f;
        sunLight.transform.rotation = Quaternion.Euler(normalizedValue * sunAngle, rotationAngle, 0f);

        sunLight.color = Color.Lerp(nightColor, dayColor, normalizedValue);
        sunLight.intensity = Mathf.Lerp(nightIntensity, dayIntensity, normalizedValue);

        if (normalizedValue < 0.5f) {
            moonLight.enabled = true;
            moonLight.intensity = Mathf.Lerp(0.1f, 0.5f, normalizedValue * 2f);
        }
        else {
            moonLight.enabled = false;
        }
    }
}
